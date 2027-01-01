import { audit, currentAdmin } from "@/lib/auth";
import { AUTH, MOTOR } from "@/lib/motor";
export const dynamic = "force-dynamic";
/** Só estas rotas passam. O que não está aqui não existe para o navegador. */
const ID = "[A-Za-z0-9_.@%-]+";
const REGRAS: [string, RegExp][] = [
  ["GET", new RegExp(`^(event|session|session/active|session/${ID}|session/${ID}/(message|permission)|model|fs/list|fs/read/.+|integration|credential)$`)],
  ["POST", new RegExp(`^(session|session/${ID}/(prompt|interrupt|model|agent|fork|revert/stage|revert/commit)|session/${ID}/permission/${ID}/reply|integration/${ID}/connect/key|experimental/fs/write)$`)],
  ["PATCH", new RegExp(`^session/${ID}$`)],
  ["DELETE", new RegExp(`^(session/${ID}|credential/${ID})$`)],
];
const ANOTA = /connect\/key$|^credential\/|^session\/[^/]+$/;
async function passa(req: Request, { params }: { params: Promise<{ p: string[] }> }) {
  const a = await currentAdmin(); if (!a || a.role !== "admin") return Response.json({ erro: "Sessão expirada. Entre de novo." }, { status: 401 });
  const l = (await params).p, p = l.map(encodeURIComponent).join("/"), m = req.method, u = new URL(req.url);
  if (l.some((x) => x === "." || x === "..") || !REGRAS.some(([k, r]) => k === m && r.test(p))) return Response.json({ erro: "Rota não liberada." }, { status: 404 });
  // pedido que muda algo precisa ter saído daqui
  if (m !== "GET" && req.headers.get("x-tino") !== "1") return Response.json({ erro: "Origem recusada." }, { status: 403 });
  // gravação e leitura só dentro da pasta de trabalho
  const onde = [u.searchParams.get("path"), u.searchParams.get("location[directory]")].filter((x): x is string => !!x); if (onde.some((x) => !/^\/projetos(\/|$)/.test(x) || x.split("/").includes(".."))) return Response.json({ erro: "Pasta fora do espaço de trabalho." }, { status: 403 });
  if (p === "experimental/fs/write" && !u.searchParams.get("path")) return Response.json({ erro: "Falta o caminho." }, { status: 400 });
  const corpo = m === "GET" || m === "DELETE" ? undefined : await req.arrayBuffer(); if (corpo && corpo.byteLength > 14_000_000) return Response.json({ erro: "Os anexos passam de 10 MB." }, { status: 413 });
  if (p === "session" && m === "POST") { try { const d = (JSON.parse(new TextDecoder().decode(corpo)) as { location?: { directory?: string } }).location?.directory ?? ""; if (!/^\/projetos(\/|$)/.test(d) || d.split("/").includes("..")) throw 0; } catch { return Response.json({ erro: "Pasta fora do espaço de trabalho." }, { status: 403 }); } }
  const h: Record<string, string> = { authorization: AUTH }, ct = req.headers.get("content-type"); if (ct) h["content-type"] = ct;
  let r: Response; try { r = await fetch(`${MOTOR}/api/${p}${u.search}`, { method: m, headers: h, body: corpo?.byteLength ? corpo : undefined, signal: req.signal, cache: "no-store" }); } catch (e) { if (req.signal.aborted) return new Response(null, { status: 499 }); console.error("[tino] motor", (e as Error).message); return Response.json({ erro: "O motor não respondeu. Ele pode estar reiniciando." }, { status: 502 }); }
  if (m !== "GET" && r.ok && ANOTA.test(p)) void audit(a.id, `tino_${m.toLowerCase()}_${l[0]}`, l[1]).catch(() => null);
  // a chave guardada nunca volta ao navegador
  if (p === "credential" && r.ok) { const j = (await r.json()) as { data: Record<string, unknown>[] }; return Response.json({ data: j.data.map(({ value: _, ...c }) => c) }); }
  const s = new Headers({ "cache-control": "no-store", "x-accel-buffering": "no", "x-content-type-options": "nosniff" });
  // arquivo criado pelo agente sai sempre como texto, imagem ou anexo: um HTML dele não pode rodar com a sessão aberta
  if (p.startsWith("fs/read/")) { const t = r.headers.get("content-type") ?? ""; s.set("content-type", /^image\/(png|jpeg|gif|webp)/.test(t) ? t : "text/plain; charset=utf-8"); if (u.searchParams.has("baixar")) s.set("content-disposition", "attachment"); }
  else s.set("content-type", r.headers.get("content-type") ?? "application/json");
  return new Response(r.status === 204 ? null : r.body, { status: r.status, headers: s });
}
export { passa as GET, passa as POST, passa as PATCH, passa as DELETE };
