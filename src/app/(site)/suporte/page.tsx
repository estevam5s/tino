import type { Metadata } from "next";
import { Cab } from "@/components/site/pecas";
import { ASSUNTOS } from "./assuntos";
import { Formulario } from "./formulario";
export const metadata: Metadata = { title: "Suporte", description: "Tire uma dúvida, aponte um erro ou peça os seus dados.", alternates: { canonical: "/suporte" } };
export default async function P({ searchParams }: { searchParams: Promise<{ assunto?: string }> }) { const { assunto } = await searchParams; return <><Cab t="Fale com quem faz" s="Quem lê e responde é Estevam Souza, em até cinco dias úteis. Falha de segurança: escreva por aqui antes de publicar." /><div className="mx-auto max-w-[780px] px-5"><Formulario assunto={ASSUNTOS.find((x) => x.toLowerCase().includes((assunto ?? "~").toLowerCase()))} /></div></>; }
