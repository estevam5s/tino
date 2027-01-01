import type { Metadata } from "next";
import { PERGUNTAS } from "@/lib/perguntas";
export const metadata: Metadata = { title: "Perguntas", description: "O que é o Tino, para onde vão as conversas, quais modelos ele usa e quem pode entrar.", alternates: { canonical: "/perguntas" } };
export default function P() { return <div className="mx-auto max-w-[820px] px-5 pt-16"><h1 className="text-[clamp(34px,5vw,52px)] font-medium tracking-[-.045em]">Perguntas</h1><dl className="mt-10 grid gap-9">{PERGUNTAS.map(([p, x]) => <div key={p}><dt className="text-[19px] font-medium">{p}</dt><dd className="mt-2 max-w-[66ch] text-[16.5px] text-(--t2)">{x}</dd></div>)}</dl></div>; }
