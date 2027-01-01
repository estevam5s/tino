import type { Metadata } from "next";
import { ASSUNTOS } from "./assuntos";
import { Formulario } from "./formulario";
export const metadata: Metadata = { title: "Suporte", description: "Tire uma dúvida, aponte um erro ou peça os seus dados.", alternates: { canonical: "/suporte" } };
export default async function P({ searchParams }: { searchParams: Promise<{ assunto?: string }> }) { const { assunto } = await searchParams; return <div className="mx-auto max-w-[820px] px-5 pt-16"><h1 className="text-[clamp(34px,5vw,52px)] font-medium tracking-[-.045em]">Suporte</h1><p className="mb-9 mt-3 max-w-[60ch] text-[17px] text-(--t2)">Quem lê e responde é Estevam Souza, em até cinco dias úteis. Falha de segurança: escreva por aqui antes de publicar.</p><Formulario assunto={ASSUNTOS.find((x) => x.toLowerCase().includes((assunto ?? "~").toLowerCase()))} /></div>; }
