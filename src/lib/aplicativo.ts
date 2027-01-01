import "server-only";
import { randomInt } from "node:crypto";
import { audit } from "./auth";
import { sha256, token } from "./crypto";
import { one, q } from "./db";
import { cortarExcesso, regras } from "./protecao";

/** Sem letras e números que se confundem na leitura. */
const LETRAS = "BCDFGHJKLMNPQRSTVWXZ23456789";
export const MINUTOS = 10;
export const limpaCodigo = (c: string) => { const x = c.toUpperCase().replace(/[^A-Z0-9]/g, ""); return x.length === 8 && [...x].every((l) => LETRAS.includes(l)) ? `${x.slice(0, 4)}-${x.slice(4)}` : null; };
/** O nome do aparelho vem do aplicativo: só texto simples, e curto. */
export const limpaAparelho = (v: unknown) => `Aplicativo do Tino em ${(typeof v === "string" ? v.replace(/[^\p{L}\p{N} ().,'_-]/gu, "").replace(/\s+/g, " ").trim().slice(0, 60) : "") || "um aparelho"}`;

export async function pedir(aparelho: string, ip: string) {
  await q("delete from app_pedidos where expires_at < now() - interval '1 day'");
  const codigo = limpaCodigo(Array.from({ length: 8 }, () => LETRAS[randomInt(LETRAS.length)]).join(""))!, segredo = token();
  await q(`insert into app_pedidos (codigo, segredo_hash, aparelho, ip, expires_at) values ($1,$2,$3,$4, now() + interval '${MINUTOS} minutes')`, [codigo, sha256(segredo), aparelho, ip]);
  return { codigo, segredo };
}
export type PedidoApp = { id: string; codigo: string; aparelho: string; ip: string | null; em: string };
export const acharPedido = (codigo: string) => one<PedidoApp>("select id, codigo, aparelho, ip, em from app_pedidos where codigo=$1 and estado='espera' and expires_at > now() order by id desc limit 1", [codigo]);
export async function responder(id: string, admin: number, sim: boolean) {
  const r = await one<{ aparelho: string }>("update app_pedidos set estado=$3, admin_id=$2 where id=$1 and estado='espera' and expires_at > now() returning aparelho", [id, admin, sim ? "sim" : "nao"]);
  if (r) await audit(admin, sim ? "liberar_app" : "recusar_app", r.aparelho);
  return !!r;
}
/** O aplicativo troca o segredo pelo passe, uma vez só. */
export async function pegar(segredo: string, ip: string) {
  const h = sha256(segredo), p = await one<{ id: string; estado: string; vale: boolean }>("select id, estado, expires_at > now() as vale from app_pedidos where segredo_hash=$1", [h]);
  if (!p || !p.vale || p.estado === "usado") return { estado: "venceu" as const };
  if (p.estado !== "sim") return { estado: p.estado === "nao" ? ("recusado" as const) : ("espera" as const) };
  const u = await one<{ admin_id: number; aparelho: string; name: string; email: string }>("update app_pedidos p set estado='usado' from admins a where p.id=$1 and p.estado='sim' and a.id=p.admin_id and a.role='admin' and not a.suspenso returning p.admin_id, p.aparelho, a.name, a.email", [p.id]);
  if (!u) return { estado: "venceu" as const };
  const passe = token(), s = await one<{ id: number }>("insert into sessions (admin_id, token_hash, ip, user_agent, expires_at, method, conferida_em) values ($1,$2,$3,$4, now() + interval '30 days', 'aplicativo', now()) returning id", [u.admin_id, sha256(passe), ip, u.aparelho]);
  await cortarExcesso(u.admin_id, (await regras(u.admin_id)).limite, s!.id);
  return { estado: "pronto" as const, passe, nome: u.name, email: u.email };
}
