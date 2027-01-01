import type { Metadata } from "next";
import Link from "next/link";
import { Cab } from "@/components/site/pecas";
import { LEGAL, LEGAL_DATA } from "@/lib/legal";
export const metadata: Metadata = { title: "Documentos legais", description: "Termos, privacidade, cookies, LGPD e segurança do Tino.", alternates: { canonical: "/legal" } };
export default function P() { return <><Cab t="Documentos legais" s={`Nove textos curtos, atualizados em ${LEGAL_DATA}.`} /><ul className="mx-auto max-w-[1000px] divide-y divide-(--linha) border-y border-(--linha) px-5">{LEGAL.map((d) => <li key={d.slug}><Link href={`/legal/${d.slug}`} className="grid gap-x-10 gap-y-1 py-6 transition-colors hover:text-white md:grid-cols-2"><b className="m text-[18px] font-medium text-white">{d.titulo}</b><span className="block text-(--t3)">{d.resumo}</span></Link></li>)}</ul></>; }
