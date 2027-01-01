import type { Metadata } from "next";
import { Cab, Fim } from "@/components/site/pecas";
import { PERGUNTAS } from "@/lib/perguntas";
export const metadata: Metadata = { title: "Perguntas", description: "O que é o Tino, para onde vão as conversas, quais modelos ele usa e quem pode entrar.", alternates: { canonical: "/perguntas" } };
export default function P() { return <><Cab t="Perguntas" s="As dúvidas que aparecem primeiro, respondidas sem rodeio." /><dl className="mx-auto max-w-[1000px] px-5">{PERGUNTAS.map(([p, x]) => <div key={p} className="grid gap-x-12 gap-y-2 border-t border-(--linha) py-8 md:grid-cols-[.8fr_1.2fr]"><dt className="m text-[19px] font-medium text-white">{p}</dt><dd className="max-w-[62ch] text-[16.5px] leading-relaxed text-(--t2)">{x}</dd></div>)}</dl><Fim t="Ficou alguma dúvida?" l={[["/suporte", "Escrever para o suporte"], ["/guia", "Ler o guia"]]} /></>; }
