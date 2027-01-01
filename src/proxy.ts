// a lista precisa ser fixa aqui; testes/texto.test.ts confere que ela bate com lib/rotas
import { NextResponse, type NextRequest } from "next/server";
export function proxy(req: NextRequest) {
  if (req.cookies.get("tino_sessao")) return NextResponse.next();
  const p = req.nextUrl.pathname; if (p.startsWith("/api/") && req.headers.get("authorization")?.startsWith("Bearer ")) return NextResponse.next(); // o passe do aplicativo é conferido na rota
  if (p.startsWith("/api/")) return NextResponse.json({ erro: "Sessão expirada. Entre de novo." }, { status: 401 });
  const u = req.nextUrl.clone(); u.pathname = "/login"; u.search = `?next=${encodeURIComponent(p)}`; return NextResponse.redirect(u);
}
export const config = { matcher: ["/novo", "/c/:path*", "/conversas", "/projetos/:path*", "/biblioteca", "/criacoes", "/modelos", "/ajustes", "/meu", "/aplicativo/:path*", "/plugins", "/tarefas", "/inspiracao", "/slides", "/3d", "/api/motor/:path*", "/api/ollama/:path*"] };
