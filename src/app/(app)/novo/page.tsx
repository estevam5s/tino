import { requireDono } from "@/lib/auth";
import { Novo } from "@/components/tino/novo";
export const metadata = { title: "Nova conversa" };
export default async function P() { const a = await requireDono(), h = Number(new Intl.DateTimeFormat("pt-BR", { hour: "numeric", hourCycle: "h23", timeZone: "America/Sao_Paulo" }).format(new Date())); return <Novo ola={`${h < 5 ? "Ainda acordado" : h < 12 ? "Bom dia" : h < 18 ? "Boa tarde" : "Boa noite"}, ${a.name.split(" ")[0]}`.replace("Ainda acordado", "Boa madrugada")} />; }
