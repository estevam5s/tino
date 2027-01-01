import "server-only";
import { one, q } from "./db";
import { estado, temSegunda } from "./seguranca";

export const HORAS = [1, 4, 12, 24, 168], LIMITES = [0, 1, 2, 3, 5];
export type Regras = { horas: number; limite: number };
export type Evento = { id: string; em: string; certo: boolean; oque: string; ip: string | null };
export type Nova = { id: number; ip: string | null; aparelho: string; em: string };

export async function regras(admin: number): Promise<Regras> {
  const r = await one<{ session_hours: number; max_sessions: number }>("select session_hours, max_sessions from admin_security where admin_id=$1", [admin]);
  return { horas: r?.session_hours ?? 12, limite: r?.max_sessions ?? 0 };
}

/** Passou do limite de aparelhos: encerra os usados há mais tempo. A sessão recém-aberta nunca sai. */
export async function cortarExcesso(admin: number, limite: number, fica: number) {
  if (limite < 1) return;
  await q(`update sessions set revoked_at=now() where id in (
    select id from sessions where admin_id=$1 and id<>$2 and revoked_at is null and expires_at>now() order by last_seen_at desc offset $3)`, [admin, fica, limite - 1]);
}

/** "Chrome no Mac", a partir do que o navegador informa. */
export function aparelho(ua: string | null) {
  const u = ua ?? ""; if (u.startsWith("Aplicativo do Tino")) return u;
  const nav = /Edg\//.test(u) ? "Edge" : /OPR\//.test(u) ? "Opera" : /Firefox\//.test(u) ? "Firefox" : /Chrome\//.test(u) ? "Chrome ou Brave" : /Safari\//.test(u) ? "Safari" : "Navegador desconhecido";
  const so = /iPhone/.test(u) ? "iPhone" : /iPad/.test(u) ? "iPad" : /Android/.test(u) ? "Android" : /Mac OS X/.test(u) ? "Mac" : /Windows/.test(u) ? "Windows" : /Linux/.test(u) ? "Linux" : "";
  return so ? `${nav} no ${so}` : nav;
}

/** Sessões abertas por um navegador que a conta nunca tinha usado, ainda sem resposta do dono. */
export async function novas(admin: number, esta: number): Promise<Nova[]> {
  const r = await q<{ id: number; ip: string | null; user_agent: string | null; created_at: string }>(
    `select s.id, s.ip, s.user_agent, s.created_at from sessions s
      where s.admin_id=$1 and s.id<>$2 and s.conferida_em is null and s.created_at > now() - interval '30 days'
        and exists (select 1 from sessions o where o.admin_id=s.admin_id and o.id<s.id)
        and not exists (select 1 from sessions o where o.admin_id=s.admin_id and o.id<s.id and o.user_agent is not distinct from s.user_agent)
      order by s.id desc limit 3`, [admin, esta]);
  return r.map((x) => ({ id: x.id, ip: x.ip, aparelho: aparelho(x.user_agent), em: x.created_at }));
}

const NOMES: Record<string, string> = {
  login: "Entrou na conta", senha_certa: "Senha certa, pediu a segunda etapa", segunda_etapa_errada: "Segunda etapa recusada", chave_recusada: "Chave recusada", encerrar_sessao: "Encerrou uma sessão",
  trancar_tudo: "Encerrou todas as sessões", bloquear_ip: "Bloqueou um endereço", liberar_ip: "Liberou um endereço", regras_acesso: "Mudou as regras de acesso", trocar_foto: "Trocou a foto", remover_foto: "Removeu a foto", baixar_dados: "Baixou os dados da conta", liberar_app: "Liberou um aplicativo", recusar_app: "Recusou um aplicativo", sair_app: "Saiu de um aplicativo",
};
const nomeDe = (a: string) => NOMES[a] ?? a.replaceAll("_", " ").replace(/^./, (c) => c.toUpperCase());

/** Tudo o que aconteceu com a conta: o registro de ações e as senhas erradas. */
export async function historico(admin: number, email: string, max = 60): Promise<Evento[]> {
  const r = await q<{ id: string; at: string; certo: boolean; action: string; ip: string | null }>(
    `select * from (
       select 'a'||id as id, at, action not in ('segunda_etapa_errada','chave_recusada') as certo, action, ip from audit_log where admin_id=$1
       union all select 't'||id, at, false, 'senha errada', ip from login_attempts where email=$2 and not ok
     ) x order by at desc limit $3`, [admin, email, max]);
  return r.map((x) => ({ id: x.id, em: x.at, certo: x.certo, oque: nomeDe(x.action), ip: x.ip }));
}

export const bloqueados = async () => (await q<{ ip: string; em: string }>("select ip, em from ip_bloqueados order by em desc"));

export type Ponto = { nome: string; certo: boolean; dica: string };
export async function exame(admin: number): Promise<Ponto[]> {
  const [e, r, a, s] = await Promise.all([estado(admin), regras(admin),
    one<{ dias: number }>("select extract(day from now()-password_changed_at)::int as dias from admins where id=$1", [admin]),
    one<{ n: number }>("select count(*)::int as n from sessions where admin_id=$1 and revoked_at is null and expires_at>now()", [admin])]);
  const segunda = temSegunda(e);
  return [
    { nome: "Segunda etapa ligada", certo: segunda, dica: "Sem ela, quem souber a senha entra." },
    { nome: "Códigos de recuperação guardados", certo: e.codigos > 2, dica: e.codigos ? `Restam ${e.codigos}. Gere outros.` : "Nascem com a primeira camada de segurança." },
    { nome: "Senha trocada há menos de um ano", certo: (a?.dias ?? 999) < 365, dica: "Troque em Trocar senha, mais abaixo." },
    { nome: "Sai sozinho quando parado", certo: e.inatividade > 0, dica: "Protege um computador esquecido aberto." },
    { nome: "Sessão de no máximo 24 horas", certo: r.horas <= 24, dica: "Sessão longa fica mais exposta." },
    { nome: "Poucos aparelhos abertos", certo: (s?.n ?? 0) <= 3, dica: `Há ${s?.n ?? 0} abertos. Encerre os que não usa.` },
  ];
}
