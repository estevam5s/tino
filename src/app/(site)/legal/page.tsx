import type { Metadata } from "next";
import Link from "next/link";
import { LEGAL, LEGAL_DATA } from "@/lib/legal";
export const metadata: Metadata = { title: "Documentos legais", description: "Termos, privacidade, cookies, LGPD e segurança do Tino.", alternates: { canonical: "/legal" } };
export default function P() { return <div className="mx-auto max-w-[820px] px-5 pt-16"><h1 className="text-[clamp(34px,5vw,52px)] font-medium tracking-[-.045em]">Documentos legais</h1><p className="mt-3 text-(--t3)">Atualizados em {LEGAL_DATA}.</p><ul className="mt-9 divide-y divide-(--linha) border-y border-(--linha)">{LEGAL.map((d) => <li key={d.slug}><Link href={`/legal/${d.slug}`} className="block py-4 hover:bg-(--f2)"><b className="text-[17.5px] font-medium">{d.titulo}</b><span className="block text-(--t3)">{d.resumo}</span></Link></li>)}</ul></div>; }
