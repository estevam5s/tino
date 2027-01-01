import { audit, currentAdmin } from "@/lib/auth";
import { AUTH, MOTOR } from "@/lib/motor";
import { guardaMcp, tiraMcp } from "@/lib/mcp";
import { liberada, mcpRuim, naPasta, reservado, tarefaRuim } from "@/lib/regras-motor";
export const dynamic = "force-dynamic";
const ANOTA = /connect\/key$|^credential\/|^experimental\/(mcp|automation)|^session\/[^/]+$/;
async function passa(req: Request, { params }: { params: Promise<{ p: string[] }> }) {
  const a = await currentAdmin(); if (!a || a.role !== "admin") return Response.json({ erro: "Sessão expirada. Entre de novo." }, { status: 401 });
  const l = (await params).p, p = l.map(encodeURIComponent).join("/"), m = req.method, u = new URL(req.url);
  if (l.some((x) => x === "." || x === "..") || !liberada(m, p)) return Response.json({ erro: "Rota não liberada." }, { status: 404 });
  // pedido que muda algo precisa ter saído daqui
  if (m !== "GET" && req.headers.get("x-tino") !== "1") return Response.json({ erro: "Origem recusada." }, { status: 403 });
  // gravação e leitura só dentro da pasta de trabalho
  const onde = [u.searchParams.get("path"), u.searchParams.get("location[directory]")].filter((x): x is string => !!x); if (!onde.every(naPasta)) return Response.json({ erro: "Pasta fora do espaço de trabalho." }, { status: 403 });
  if (p === "experimental/fs/write" && !u.searchParams.get("path")) return Response.json({ erro: "Falta o caminho." }, { status: 400 });
  const pasta = u.searchParams.get("location[directory]") ?? "/projetos", arq = p.startsWith("fs/read/") ? `${pasta}/${l.slice(2).join("/")}` : p === "experimental/fs/write" ? u.searchParams.get("path")! : ""; if (arq && reservado(arq)) return Response.json({ erro: "Este arquivo é da configuração do Tino." }, { status: 403 });
  const corpo = m === "GET" || m === "DELETE" ? undefined : await req.arrayBuffer(); if (corpo && corpo.byteLength > 14_000_000) return Response.json({ erro: "Os anexos passam de 10 MB." }, { status: 413 });
const json = () => { try { return JSON.parse(new TextDecoder().decode(corpo)) as unknown; } catch { return null; } }, nega = (erro: string, status = 400) => Response.json({ erro }, { status });
  if (p === "session" && m === "POST" && !naPasta((json() as { location?: { directory?: string } } | null)?.location?.directory)) return nega("Pasta fora do espaço de trabalho.", 403);
  if (p === "experimental/automation" && m === "POST") { const e = tarefaRuim(json()); if (e) return nega(e); }
  if (m === "PUT") { const e = mcpRuim(json()); if (e) return nega(e); }
  const h: Record<string, string> = { authorization: AUTH }, ct = req.headers.get("content-type"); if (ct) h["content-type"] = ct;
  let r: Response; try { r = await fetch(`${MOTOR}/api/${p}${u.search}`, { method: m, headers: h, body: corpo?.byteLength ? corpo : undefined, signal: req.signal, cache: "no-store" }); } catch (e) { if (req.signal.aborted) return new Response(null, { status: 499 }); console.error("[tino] motor", (e as Error).message); return Response.json({ erro: "O motor não respondeu. Ele pode estar reiniciando." }, { status: 502 }); }
  if (m !== "GET" && r.ok && ANOTA.test(p)) void audit(a.id, `tino_${m.toLowerCase()}_${l[0]}`, l[1]).catch(() => null);
  // o motor esquece o serviço ligado quando reinicia; a cópia na configuração da pasta traz ele de volta
  if (r.ok && m === "PUT") await guardaMcp(l[2], (json() as { config: object }).config); else if (r.ok && m === "DELETE" && l[1] === "mcp") await tiraMcp(l[2]);
  // a chave guardada nunca volta ao navegador
  if (p === "credential" && r.ok) { const j = (await r.json()) as { data: Record<string, unknown>[] }; return Response.json({ data: j.data.map(({ value: _, ...c }) => c) }); }
  const s = new Headers({ "cache-control": "no-store", "x-accel-buffering": "no", "x-content-type-options": "nosniff" });
  // arquivo criado pelo agente sai sempre como texto, imagem ou anexo: um HTML dele não pode rodar com a sessão aberta
  if (p.startsWith("fs/read/")) { const t = r.headers.get("content-type") ?? ""; s.set("content-type", /^image\/(png|jpeg|gif|webp)/.test(t) ? t : "text/plain; charset=utf-8"); if (u.searchParams.has("baixar")) s.set("content-disposition", "attachment"); }
  else s.set("content-type", r.headers.get("content-type") ?? "application/json");
  return new Response(r.status === 204 ? null : r.body, { status: r.status, headers: s });
}
export { passa as GET, passa as POST, passa as PATCH, passa as PUT, passa as DELETE };
