"use server";
import { isIP } from "node:net";
import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import { audit, clientIp, confirmada, logout, requireDono } from "@/lib/auth";
import { q } from "@/lib/db";
import { cortarExcesso, HORAS, LIMITES } from "@/lib/protecao";

type R = { ok?: boolean; error?: string; confirmar?: boolean };
const CONFIRME: R = { error: "Confirme que é você para continuar.", confirmar: true };
const pronto = (): R => { revalidatePath("/", "layout"); return { ok: true }; };

export async function encerrar(fd: FormData) {
  const a = await requireDono(), id = Number(fd.get("id")) || null;
  await q(id ? "update sessions set revoked_at=now() where admin_id=$1 and id=$2" : "update sessions set revoked_at=now() where admin_id=$1 and id<>$2 and revoked_at is null", [a.id, id ?? a.session_id]);
  await audit(a.id, "encerrar_sessao", String(id ?? "outras"));
  pronto();
}

/** Resposta ao aviso de aparelho novo. "Não fui eu" encerra a sessão e barra o endereço, se não for o de quem responde. */
export async function responderNova(id: number, fuiEu: boolean): Promise<R> {
  const a = await requireDono();
  const [s] = await q<{ ip: string | null }>("update sessions set conferida_em=now(), revoked_at=case when $3 then revoked_at else now() end where admin_id=$1 and id=$2 returning ip", [a.id, Number(id), !!fuiEu]);
  if (!s) return { error: "Sessão não encontrada." };
  if (!fuiEu) {
    if (s.ip && isIP(s.ip) && s.ip !== (await clientIp())) await q("insert into ip_bloqueados (ip, admin_id) values ($1,$2) on conflict do nothing", [s.ip, a.id]);
    await audit(a.id, "encerrar_sessao", String(id), { motivo: "nao_fui_eu" });
  }
  return pronto();
}

export async function definirRegras(horas: number, limite: number): Promise<R> {
  const a = await requireDono();
  if (!HORAS.includes(horas) || !LIMITES.includes(limite)) return { error: "Valor inválido." };
  if (!(await confirmada(a.session_id))) return CONFIRME;
  await q("insert into admin_security (admin_id, session_hours, max_sessions) values ($1,$2,$3) on conflict (admin_id) do update set session_hours=$2, max_sessions=$3, updated_at=now()", [a.id, horas, limite]);
  // vale já para as abertas: encurta quem passou do prazo novo, sem nunca esticar
  await q("update sessions set expires_at=least(expires_at, created_at + make_interval(hours => $2)) where admin_id=$1 and id<>$3 and revoked_at is null", [a.id, horas, a.session_id]);
  await cortarExcesso(a.id, limite, a.session_id);
  await audit(a.id, "regras_acesso", `${horas} h, ${limite || "sem limite"}`);
  return pronto();
}

export async function bloquearIp(ip: string): Promise<R> {
  const a = await requireDono(), x = String(ip).trim();
  if (!isIP(x)) return { error: "Escreva um endereço IP válido." };
  if (x === (await clientIp())) return { error: "Este é o endereço que você está usando. Bloquear trancaria você fora." };
  if (!(await confirmada(a.session_id))) return CONFIRME;
  await q("insert into ip_bloqueados (ip, admin_id) values ($1,$2) on conflict do nothing", [x, a.id]);
  await q("update sessions set revoked_at=now() where admin_id=$1 and ip=$2 and revoked_at is null", [a.id, x]);
  await audit(a.id, "bloquear_ip", x);
  return pronto();
}
export async function liberarIp(ip: string): Promise<R> {
  const a = await requireDono();
  if (!(await confirmada(a.session_id))) return CONFIRME;
  await q("delete from ip_bloqueados where ip=$1", [String(ip)]); await audit(a.id, "liberar_ip", String(ip));
  return pronto();
}

/** Encerra tudo, inclusive esta tela. */
export async function trancarTudo() {
  const a = await requireDono();
  await q("update sessions set revoked_at=now() where admin_id=$1 and revoked_at is null", [a.id]);
  await audit(a.id, "trancar_tudo"); await logout(); redirect("/login");
}

// a foto chega já cortada e reduzida pelo navegador; aqui só vale o que é imagem de verdade
const tipoDe = (b: Buffer) => b.subarray(0, 4).toString("latin1") === "RIFF" && b.subarray(8, 12).toString("latin1") === "WEBP" ? "image/webp" : b[0] === 0xff && b[1] === 0xd8 && b[2] === 0xff ? "image/jpeg" : b.subarray(1, 4).toString("latin1") === "PNG" ? "image/png" : null;
export async function trocarFoto(fd: FormData): Promise<R> {
  const a = await requireDono(), f = fd.get("foto");
  if (!(f instanceof Blob) || !f.size || f.size > 600_000) return { error: "A foto precisa ter até 600 KB depois de cortada." };
  const b = Buffer.from(await f.arrayBuffer()), tipo = tipoDe(b);
  if (!tipo) return { error: "Use uma imagem JPG, PNG ou WebP." };
  await q("insert into admin_foto (admin_id, tipo, dados) values ($1,$2,$3) on conflict (admin_id) do update set tipo=$2, dados=$3, em=now()", [a.id, tipo, b]);
  await audit(a.id, "trocar_foto"); return pronto();
}
export async function removerFoto(): Promise<R> { const a = await requireDono(); await q("delete from admin_foto where admin_id=$1", [a.id]); await audit(a.id, "remover_foto"); return pronto(); }
