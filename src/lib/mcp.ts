import "server-only";
import { AUTH, MOTOR } from "./motor";
/** Serviços MCP ligados pela pessoa, em /projetos/ttyai.json. Fica aqui, e não na tela, porque pode ter chave. */
const ARQ = "ttyai.json", LUGAR = `location%5Bdirectory%5D=${encodeURIComponent("/projetos")}`;
type C = { mcp?: { servers?: Record<string, object> } & Record<string, unknown> } & Record<string, unknown>;
const pede = (p: string, o: RequestInit = {}) => fetch(`${MOTOR}/api/${p}`, { ...o, cache: "no-store", signal: AbortSignal.timeout(12_000), headers: { authorization: AUTH, ...(o.body ? { "content-type": "application/octet-stream" } : {}) } });
async function muda(f: (s: Record<string, object>) => void) {
  const r = await pede(`fs/read/${ARQ}?${LUGAR}`);
  let c: C = {}; if (r.ok) try { c = JSON.parse(await r.text()) as C; } catch { return console.error("[tino] ttyai.json da pasta não é JSON; não mexi"); }
  const s = { ...(c.mcp?.servers ?? {}) }; f(s); c.mcp = { ...c.mcp, servers: s };
  const g = await pede(`experimental/fs/write?${LUGAR}&path=${encodeURIComponent(`/projetos/${ARQ}`)}`, { method: "POST", body: JSON.stringify(c, null, 2) });
  if (!g.ok) console.error("[tino] não guardei o serviço MCP", g.status);
}
export const guardaMcp = (nome: string, config: object) => muda((s) => { s[nome] = config; }).catch((e) => console.error("[tino] mcp", (e as Error).message));
export const tiraMcp = (nome: string) => muda((s) => { delete s[nome]; }).catch((e) => console.error("[tino] mcp", (e as Error).message));
