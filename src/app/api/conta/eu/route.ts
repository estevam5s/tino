import { currentAdmin } from "@/lib/auth";
export const dynamic = "force-dynamic";
/** O site público pergunta só se há sessão, para trocar "Entrar" por "Painel". Nenhum dado da conta sai daqui. */
export async function GET() { const a = await currentAdmin(); return Response.json({ entrou: a?.role === "admin" }, { headers: { "cache-control": "no-store" } }); }
