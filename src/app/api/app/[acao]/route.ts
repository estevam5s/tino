import { limpaAparelho, MINUTOS, pedir, pegar } from "@/lib/aplicativo";
import { audit, contaDoPasse } from "@/lib/auth";
import { q } from "@/lib/db";
import { PEDIDOS } from "@/lib/pedidos";
import { FERRAMENTAS } from "@/lib/ferramentas";
import { dentroDoLimite, ipDe } from "@/lib/limite";
import { versaoApps } from "@/lib/apps";
export const dynamic = "force-dynamic";
const nao = (erro: string, status = 400) => Response.json({ erro }, { status }), diz = (x: unknown) => Response.json(x, { headers: { "cache-control": "no-store" } });
type P = { params: Promise<{ acao: string }> };
export async function GET(req: Request, { params }: P) {
  const { acao } = await params;
  if (acao === "versao") return diz(await versaoApps());
  const a = await contaDoPasse(req); if (!a || a.role !== "admin") return nao("Este aparelho não está ligado à conta.", 401);
  // textos e atalhos vêm daqui: mudou no site, muda no aplicativo sem baixar de novo
  if (acao === "eu") return diz({ nome: a.name, email: a.email, ferramentas: FERRAMENTAS, pedidos: PEDIDOS });
  return nao("Rota não liberada.", 404);
}
export async function POST(req: Request, { params }: P) {
  const { acao } = await params, ip = ipDe(req); if (req.headers.get("x-tino") !== "1") return nao("Origem recusada.", 403);
  if (Number(req.headers.get("content-length") ?? 0) > 2000) return nao("Pedido grande demais.", 413);
  const c = (await req.json().catch(() => ({}))) as { aparelho?: unknown; segredo?: unknown } | null;
  if (acao === "pedir") { if (!dentroDoLimite(`app:${ip}`, 10, 600)) return nao("Muitos pedidos. Espere dez minutos.", 429); const r = await pedir(limpaAparelho(c?.aparelho), ip); return diz({ ...r, caminho: `/aplicativo/${r.codigo}`, segundos: MINUTOS * 60 }); }
  if (acao === "pegar") { if (!dentroDoLimite(`pegar:${ip}`, 400, 600)) return nao("Muitos pedidos. Espere um pouco.", 429); return typeof c?.segredo === "string" && c.segredo.length < 200 ? diz(await pegar(c.segredo, ip)) : nao("Falta o segredo."); }
  if (acao === "sair") { const a = await contaDoPasse(req); if (a) { await q("update sessions set revoked_at=now() where id=$1", [a.session_id]); await audit(a.id, "sair_app"); } return diz({ ok: true }); }
  return nao("Rota não liberada.", 404);
}
