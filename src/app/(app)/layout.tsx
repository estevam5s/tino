import type { Metadata } from "next";
import { cookies } from "next/headers";
import { JanelaConfirmar } from "@/components/seguranca/confirmar";
import { Casca } from "@/components/tino/casca";
import { AparelhoNovo } from "@/components/tino/protecao";
import { requireDono } from "@/lib/auth";
import { versaoFoto } from "@/lib/foto";
import { novas } from "@/lib/protecao";
export const metadata: Metadata = { robots: { index: false } };
export const dynamic = "force-dynamic";
export default async function Dentro({ children }: { children: React.ReactNode }) { const a = await requireDono(), [foto, n] = await Promise.all([versaoFoto(a.id), novas(a.id, a.session_id)]); return <Casca nome={a.name.split(" ")[0]} email={a.email} foto={foto} fixo={(await cookies()).get("tino_menu")?.value !== "solto"}>{children}<JanelaConfirmar /><AparelhoNovo l={n} /></Casca>; }
