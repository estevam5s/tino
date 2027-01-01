import type { Metadata } from "next";
import Link from "next/link";
import { notFound } from "next/navigation";
import { docLegal, LEGAL, LEGAL_DATA } from "@/lib/legal";
import { md } from "@/lib/md";
export const dynamicParams = false;
export const generateStaticParams = () => LEGAL.map((d) => ({ slug: d.slug }));
type P = { params: Promise<{ slug: string }> };
export async function generateMetadata({ params }: P): Promise<Metadata> { const { slug } = await params, d = docLegal(slug); return d ? { title: d.titulo, description: `${d.resumo} Atualizado em ${LEGAL_DATA}.`, alternates: { canonical: `/legal/${slug}` } } : {}; }
export default async function Documento({ params }: P) { const d = docLegal((await params).slug); if (!d) notFound(); const { html } = await md(d.secoes.map((s) => `## ${s.h.replace(/^(\d+)\./, "$1\\.")}\n\n${(s.p ?? []).join("\n\n")}\n\n${(s.l ?? []).map((x) => `- ${x}`).join("\n")}`).join("\n\n")); return <div className="mx-auto max-w-[780px] px-5 pt-20"><Link href="/legal" className="text-[14.5px] text-(--t3) underline underline-offset-4">Documentos legais</Link><h1 className="mt-4 text-[clamp(30px,4.4vw,46px)] font-medium leading-[1.1] tracking-[-.04em]">{d.titulo}</h1><p className="mb-10 mt-3 text-(--t3)">{d.resumo} Atualizado em {LEGAL_DATA}.</p><article className="tn-md text-(--t2)" dangerouslySetInnerHTML={{ __html: html }} /></div>; }
