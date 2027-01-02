import { abre, versaoApps } from "@/lib/apps";
import { q } from "@/lib/db";
import { dentroDoLimite, ipDe } from "@/lib/limite";
export const dynamic = "force-dynamic";
type P = { params: Promise<{ arquivo: string }> };
const acha = async ({ params }: P) => { const { arquivo } = await params, v = await versaoApps(); return { v, arquivo, p: v.pacotes.find((x) => x.arquivo === arquivo) }; };
const TIPO = (a: string) => (a.endsWith(".apk") ? "application/vnd.android.package-archive" : a.endsWith(".dmg") ? "application/x-apple-diskimage" : a.endsWith(".gz") ? "application/gzip" : "application/octet-stream");
export async function GET(req: Request, c: P) {
  const { v, arquivo, p } = await acha(c);
  if (arquivo === "SOMAS.txt" && v.pacotes.length) return new Response(v.pacotes.map((x) => `${x.sha256}  ${x.arquivo}`).join("\n") + "\n", { headers: { "content-type": "text/plain; charset=utf-8" } });
  if (!p) return new Response("Arquivo não encontrado.\n", { status: 404 });
  const faixa = req.headers.get("range")?.match(/^bytes=(\d+)-(\d*)$/), de = faixa ? Number(faixa[1]) : 0, ate = faixa?.[2] ? Math.min(Number(faixa[2]), p.bytes - 1) : p.bytes - 1;
  if (de > ate) return new Response(null, { status: 416, headers: { "content-range": `bytes */${p.bytes}` } });
  if (!dentroDoLimite(`app:${ipDe(req)}:${faixa ? "parte" : "baixar"}`, faixa ? 300 : 20, 3600)) return new Response("Muitos downloads seguidos. Espere uma hora.\n", { status: 429, headers: { "retry-after": "3600" } });
  if (!de) void q("insert into app_baixadas (dia, versao, alvo) values ((now() at time zone 'America/Sao_Paulo')::date, $1, $2) on conflict (dia, versao, alvo) do update set n = app_baixadas.n + 1", [v.versao, p.alvo]).catch(() => null);
  const f = await abre(arquivo), s = f.createReadStream({ start: de, end: ate }), corpo = new ReadableStream<Uint8Array>({ start(k) { s.on("data", (x) => { k.enqueue(new Uint8Array(x as Buffer)); if ((k.desiredSize ?? 1) <= 0) s.pause(); }); s.on("end", () => k.close()); s.on("error", (e) => k.error(e)); }, pull() { s.resume(); }, cancel() { s.destroy(); } }, new ByteLengthQueuingStrategy({ highWaterMark: 1 << 20 }));
  return new Response(corpo, { status: faixa ? 206 : 200, headers: { "content-type": TIPO(arquivo), "content-length": String(ate - de + 1), "accept-ranges": "bytes", ...(faixa ? { "content-range": `bytes ${de}-${ate}/${p.bytes}` } : {}), "content-disposition": `attachment; filename="${arquivo}"`, "cache-control": "public, max-age=3600", etag: `"${p.sha256.slice(0, 32)}"` } });
}
export async function HEAD(_: Request, c: P) { const { p, arquivo } = await acha(c); return new Response(null, p ? { headers: { "content-length": String(p.bytes), "content-type": TIPO(arquivo), "accept-ranges": "bytes" } } : { status: 404 }); }
