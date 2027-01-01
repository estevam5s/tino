import { audit, currentAdmin } from "@/lib/auth";
import { MAIOR, OLLAMA } from "@/lib/motor";
import { partesModelo } from "@/lib/nome-modelo";
export const dynamic = "force-dynamic";
const nao = (erro: string, status = 400) => Response.json({ erro }, { status }), gb = (n: number) => `${(n / 1e9).toLocaleString("pt-BR", { maximumFractionDigits: 1 })} GB`;
type P = { params: Promise<{ acao: string }> };
export async function GET(_: Request, { params }: P) {
  const a = await currentAdmin(); if (!a || a.role !== "admin") return nao("Sessão expirada. Entre de novo.", 401); if ((await params).acao !== "lista") return nao("Rota não liberada.", 404);
  try { const pega = async (p: string) => (await fetch(`${OLLAMA}/api/${p}`, { cache: "no-store", signal: AbortSignal.timeout(8000) })).json(), [t, ps, v] = await Promise.all([pega("tags"), pega("ps"), pega("version")]); return Response.json({ modelos: t.models ?? [], ligados: (ps.models ?? []).map((x: { name: string }) => x.name), versao: v.version, maior: MAIOR }); } catch { return nao("O Ollama não respondeu.", 502); }
}
export async function POST(req: Request, { params }: P) {
  const a = await currentAdmin(); if (!a || a.role !== "admin") return nao("Sessão expirada. Entre de novo.", 401); if (req.headers.get("x-tino") !== "1") return nao("Origem recusada.", 403);
  const { acao } = await params, m = partesModelo(String(((await req.json().catch(() => ({}))) as { nome?: string }).nome ?? "")); if (!m) return nao("Escreva o nome como aparece no Ollama, por exemplo qwen3.5:2b.");
  try {
    if (acao === "apagar") { const r = await fetch(`${OLLAMA}/api/delete`, { method: "DELETE", body: JSON.stringify({ model: m.inteiro }) }); if (!r.ok) return nao("Não consegui apagar esse modelo.", 502); await audit(a.id, "tino_apagar_modelo", m.inteiro); return Response.json({ ok: true }); }
    if (acao !== "baixar") return nao("Rota não liberada.", 404);
    // o tamanho é conferido antes: um modelo maior que a memória reservada travaria o servidor
    const f = await fetch(`https://registry.ollama.ai/v2/${m.espaco}/${m.nome}/manifests/${m.tag}`, { headers: { accept: "application/vnd.docker.distribution.manifest.v2+json" }, signal: AbortSignal.timeout(10_000) }); if (!f.ok) return nao(`Não achei ${m.inteiro} no Ollama.`, 404);
    const n = ((await f.json()) as { layers?: { size: number }[] }).layers?.reduce((s, x) => s + x.size, 0) ?? 0; if (!n) return nao("Esse modelo roda na nuvem do Ollama, não aqui."); if (n > MAIOR) return nao(`${m.inteiro} tem ${gb(n)}. O limite deste servidor é ${gb(MAIOR)}.`);
    await audit(a.id, "tino_baixar_modelo", m.inteiro);
    const r = await fetch(`${OLLAMA}/api/pull`, { method: "POST", body: JSON.stringify({ model: m.inteiro }), signal: req.signal }); return new Response(r.body, { status: r.status, headers: { "content-type": "application/x-ndjson", "cache-control": "no-store", "x-accel-buffering": "no" } });
  } catch (e) { return req.signal.aborted ? new Response(null, { status: 499 }) : (console.error("[tino] ollama", (e as Error).message), nao("O Ollama não respondeu.", 502)); }
}
