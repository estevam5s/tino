import { quemPede } from "@/lib/auth";
import { one } from "@/lib/db";
export const dynamic = "force-dynamic";
export async function GET(req: Request) {
  const a = await quemPede(req); if (!a) return new Response(null, { status: 401 });
  const f = await one<{ tipo: string; dados: Buffer }>("select tipo, dados from admin_foto where admin_id=$1", [a.id]); if (!f) return new Response(null, { status: 404 });
  return new Response(new Uint8Array(f.dados), { headers: { "content-type": f.tipo, "cache-control": "private, max-age=86400", "x-content-type-options": "nosniff", "content-security-policy": "default-src 'none'" } });
}
