import { audit, currentAdmin } from "@/lib/auth";
import { q } from "@/lib/db";
import { historico, regras } from "@/lib/protecao";
import { chaves, estado } from "@/lib/seguranca";
export const dynamic = "force-dynamic";
/** Cópia do que a conta guarda. Senha, segredos e chaves ficam de fora. ?tipo=historico devolve planilha. */
export async function GET(req: Request) {
  const a = await currentAdmin(); if (!a || a.role !== "admin") return Response.json({ erro: "Sessão expirada. Entre de novo." }, { status: 401 });
  const h = await historico(a.id, a.email, 5000), dia = new Date().toISOString().slice(0, 10), cab = (n: string, t: string) => ({ "content-type": t, "content-disposition": `attachment; filename="${n}"`, "cache-control": "no-store" });
  await audit(a.id, "baixar_dados");
  if (new URL(req.url).searchParams.get("tipo") === "historico") {
    const c = (v: unknown) => `"${String(v ?? "").replace(/^[=+\-@]/, "'$&").replaceAll('"', '""')}"`;
    return new Response("\ufeff" + [["Quando", "O que", "Resultado", "Endereço"], ...h.map((e) => [new Date(e.em).toISOString(), e.oque, e.certo ? "certo" : "recusado", e.ip])].map((l) => l.map(c).join(";")).join("\r\n"), { headers: cab(`tino-historico-${dia}.csv`, "text/csv; charset=utf-8") });
  }
  const [e, r, k, s] = await Promise.all([estado(a.id), regras(a.id), chaves(a.id), q("select ip, user_agent, method, created_at, last_seen_at, expires_at, revoked_at from sessions where admin_id=$1 order by id desc limit 500", [a.id])]);
  return new Response(JSON.stringify({ gerado_em: new Date().toISOString(), conta: { nome: a.name, email: a.email }, seguranca: e, regras: r, chaves: k.map((x) => ({ nome: x.name, tipo: x.kind, criada_em: x.created_at })), sessoes: s, historico: h }, null, 2), { headers: cab(`tino-conta-${dia}.json`, "application/json; charset=utf-8") });
}
