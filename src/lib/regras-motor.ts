import { isIP } from "node:net";
/** O que a tela pode pedir ao motor. O que não está aqui não existe para o navegador. */
const ID = "[A-Za-z0-9_.@%-]+";
export const REGRAS: [string, RegExp][] = [
  ["GET", new RegExp(`^(event|session|session/active|session/${ID}|session/${ID}/(message|permission)|model|fs/list|fs/read/.+|integration|credential|mcp|skill|experimental/automation|experimental/session/stats)$`)],
  ["POST", new RegExp(`^(session|session/${ID}/(prompt|interrupt|model|agent|fork|revert/stage|revert/commit)|session/${ID}/permission/${ID}/reply|integration/${ID}/connect/key|experimental/fs/write|experimental/automation|experimental/automation/${ID}/(pause|resume|run)|experimental/mcp/${ID}/(connect|disconnect))$`)],
  ["PUT", /^experimental\/mcp\/[a-z0-9-]{1,40}$/],
  ["PATCH", new RegExp(`^session/${ID}$`)],
  ["DELETE", new RegExp(`^(session/${ID}|credential/${ID}|experimental/automation/${ID}|experimental/mcp/${ID})$`)],
];
export const liberada = (m: string, p: string) => REGRAS.some(([k, r]) => k === m && r.test(p));
export const naPasta = (d: unknown): d is string => typeof d === "string" && /^\/projetos(\/|$)/.test(d) && !d.split("/").includes("..");
/** A configuração do motor fica na pasta de trabalho e pode ter chave de serviço: a tela não lê nem grava. */
export const reservado = (caminho: string) => { const [a, ...r] = caminho.replace(/^\/projetos\/?/, "").split("/"); return [a, ...r].some((x) => x === ".ttyai" || x === ".opencode" || /^(ttyai|opencode)\.jsonc?$/.test(x)); };

const INTERNO = /(^|\.)(localhost|local|internal|lan|home|arpa)$/i;
/** Serviço MCP: só endereço público por https. Devolve o erro ou null. */
export function mcpRuim(c: unknown): string | null {
  const x = c as { config?: { type?: string; url?: string; headers?: Record<string, unknown> } } | null, k = x?.config;
  if (!k || k.type !== "remote" || typeof k.url !== "string") return "Só dá para ligar serviço MCP por endereço.";
  if (Object.keys(x!).some((y) => y !== "config") || Object.keys(k).some((y) => !["type", "url", "headers"].includes(y))) return "Pedido com campo a mais.";
  let u: URL; try { u = new URL(k.url); } catch { return "Endereço inválido."; }
  if (u.protocol !== "https:" || u.username || u.password) return "O endereço precisa começar com https e não pode levar senha.";
  const h = u.hostname.replace(/^\[|\]$/g, ""); if (isIP(h) || !h.includes(".") || INTERNO.test(h)) return "Use o nome público do serviço, não um IP nem um nome interno.";
  if (k.headers && (Object.keys(k.headers).length > 3 || Object.values(k.headers).some((v) => typeof v !== "string" || v.length > 2100 || /[\r\n]/.test(v)))) return "Chave de acesso inválida.";
  return null;
}
/** Tarefa agendada: só pedido ao modelo, na própria conversa, com intervalo que não esgota a cota. */
export function tarefaRuim(c: unknown): string | null {
  const x = c as { sessionID?: string; directory?: string; name?: string; trigger?: { type?: string; every?: string; cron?: string; at?: string }; action?: { type?: string; prompt?: string; to?: { session?: string } } } | null;
  if (!x || !naPasta(x.directory)) return "Pasta fora do espaço de trabalho.";
  if (typeof x.name !== "string" || !x.name.trim() || x.name.length > 120) return "A tarefa precisa de um nome.";
  if (x.action?.type !== "prompt" || typeof x.action.prompt !== "string" || !x.action.prompt.trim() || x.action.prompt.length > 4000) return "Escreva o que o Tino deve fazer.";
  if (!x.sessionID || x.action.to?.session !== x.sessionID) return "A tarefa precisa responder na própria conversa.";
  const t = x.trigger;
  if (t?.type === "at") return typeof t.at === "string" && /^\d{4}-\d\d-\d\dT\d\d:\d\d(:\d\d)?$/.test(t.at) ? null : "Dia e hora inválidos.";
  if (t?.type === "every") { const m = t.every?.match(/^(\d{1,4}) (minutes?|hours?|days?)$/); return m && Number(m[1]) * (m[2].startsWith("m") ? 1 : m[2].startsWith("h") ? 60 : 1440) >= 15 ? null : "O intervalo mínimo é de 15 minutos."; }
  if (t?.type === "cron") return /^([0-5]?\d) ([01]?\d|2[0-3]) \* \* (\*|[0-6]|1-5)$/.test(t.cron ?? "") ? null : "Horário inválido.";
  return "Escolha quando a tarefa roda.";
}
