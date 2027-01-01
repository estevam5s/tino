import Link from "next/link";
import Script from "next/script";
import ChatSistema from "@/components/chat-sistema";
import { Olho } from "@/components/marca";
import { LEGAL_LINKS } from "@/lib/legal-links";
const M: [string, string][] = [["/#modelos", "Modelos"], ["/#modos", "O que ele faz"], ["/perguntas", "Perguntas"], ["/suporte", "Suporte"]];
export default function Site({ children }: { children: React.ReactNode }) {
  return <><header className="mx-auto flex h-[72px] w-full max-w-[1180px] items-center gap-6 px-5 sm:px-8"><Link href="/" className="flex items-center gap-2.5 text-[21px] font-semibold tracking-[-.035em]" aria-label="Tino, começo"><Olho className="size-8" />Tino</Link><nav aria-label="Site" className="ml-auto flex gap-6 text-[15px] max-md:hidden">{M.map(([h, n]) => <Link key={h} href={h} className="py-2 text-(--t2) hover:text-(--t1)">{n}</Link>)}</nav><Link href="/novo" prefetch={false} className="tn-b tn-b1 max-md:ml-auto">Entrar</Link></header>
    <main id="conteudo" tabIndex={-1} className="outline-none">{children}</main>
    <footer className="mt-28 border-t border-(--linha)"><div className="mx-auto grid max-w-[1180px] gap-10 px-5 py-12 text-[14.5px] sm:px-8 md:grid-cols-[1.2fr_.7fr_2fr]"><div><p className="flex items-center gap-2 text-[17px] font-semibold"><Olho className="size-6" />Tino</p><p className="mt-3 max-w-[34ch] text-(--t3)">Feito por <a href="https://www.estevamsouza.com.br" className="underline underline-offset-4">Estevam Souza</a> sobre a <a href="https://ttyai.77-216-203-35.sslip.io" className="underline underline-offset-4">ttyai</a>.</p></div><nav aria-label="Páginas"><ul className="grid gap-1">{M.map(([h, n]) => <li key={h}><Link href={h} className="inline-block py-1 text-(--t2) hover:text-(--t1)">{n}</Link></li>)}</ul></nav><nav aria-label="Documentos legais"><ul className="grid gap-x-8 gap-y-1 sm:grid-cols-2">{LEGAL_LINKS.map(([h, n]) => <li key={h}><Link href={h} prefetch={false} className="inline-block py-1 text-(--t2) hover:text-(--t1)">{n}</Link></li>)}</ul></nav></div></footer><ChatSistema /><Script src="https://sistemas.estevamsouza.com.br/m.js" strategy="lazyOnload" data-s="tino.77-216-203-35.sslip.io" /></>;
}
