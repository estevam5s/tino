import Link from "next/link";
import Script from "next/script";
import "./site.css";
import ChatSistema from "@/components/chat-sistema";
import { Olho } from "@/components/marca";
import { LinkEntrar, Topo } from "@/components/site/topo";
import { LEGAL_LINKS } from "@/lib/legal-links";
import { BATUTA, TTYAI } from "@/lib/site";
const C: [string, [string, string][]][] = [["Tino", [["/recursos", "Recursos"], ["/catalogo", "Modelos"], ["/novidades", "Novidades"], ["/baixar", "Baixar"], ["/novo", "Entrar"]]], ["Aprender", [["/guia", "Guia"], ["/perguntas", "Perguntas"], ["/seguranca", "Segurança"], ["/suporte", "Suporte"]]], ["Da mesma oficina", [[TTYAI, "ttyai, no terminal"], [BATUTA, "Batuta, o editor"], ["https://aft-lang.com.br", "Aft, a linguagem"], ["https://github.com/estevam5s", "GitHub"]]], ["Documentos", LEGAL_LINKS]];
export default function Site({ children }: { children: React.ReactNode }) {
  return <div className="st"><Topo /><main id="conteudo" tabIndex={-1} className="outline-none">{children}</main>
    <footer className="st-rod mt-36"><div className="cx relative pb-16 pt-16"><div className="grid gap-x-10 gap-y-12 sm:grid-cols-2 lg:grid-cols-[repeat(3,1fr)_1.5fr]">{C.map(([t, l]) => <nav key={t} aria-label={t}><h2 className="!text-[14.5px] !tracking-normal">{t}</h2><ul className="mt-4 grid gap-1">{l.map(([h, n]) => <li key={h}>{h.startsWith("http") ? <a href={h} className="inline-block py-1">{n}</a> : h === "/novo" ? <LinkEntrar className="inline-block py-1" /> : <Link href={h} prefetch={false} className="inline-block py-1">{n}</Link>}</li>)}</ul></nav>)}</div><div className="mt-16 flex flex-wrap items-center justify-between gap-4 text-[13.5px] text-(--t3)"><p className="m flex items-center gap-2 text-[17px] text-white"><Olho className="size-6" />Tino</p><p>© 2026-2027 Estevam Souza, Florianópolis. Os nomes de modelos e provedores são dos seus donos.</p></div></div></footer>
    <ChatSistema /><Script src="https://sistemas.estevamsouza.com.br/m.js" strategy="lazyOnload" data-s="tino.77-216-203-35.sslip.io" /></div>;
}
