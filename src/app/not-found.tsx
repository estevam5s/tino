import type { Metadata } from "next";
import Link from "next/link";
import "./(site)/site.css";
import { Perdido } from "@/components/site/rostos";
export const metadata: Metadata = { title: "Página não encontrada", robots: { index: false } };
export default function NaoAchei() { return <main id="conteudo" className="st grid min-h-dvh place-items-center px-5 text-center"><div><Perdido /><h1 className="mt-7 text-[clamp(30px,5vw,48px)] font-medium tracking-[-.04em]">Olhei e não achei</h1><p className="mx-auto mt-3 max-w-[44ch] text-[17px] text-(--t2)">Esta página não existe, ou a conversa foi apagada.</p><div className="mt-8 flex flex-wrap justify-center gap-2.5"><Link href="/novo" prefetch={false} className="tn-b tn-b1">Nova conversa</Link><Link href="/" className="tn-b">Ir para o começo</Link></div></div></main>; }
