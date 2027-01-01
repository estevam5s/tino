import type { Metadata } from "next";
import { cookies } from "next/headers";
import { JanelaConfirmar } from "@/components/seguranca/confirmar";
import { Casca } from "@/components/tino/casca";
import { requireDono } from "@/lib/auth";
export const metadata: Metadata = { robots: { index: false } };
export const dynamic = "force-dynamic";
export default async function Dentro({ children }: { children: React.ReactNode }) { const a = await requireDono(); return <Casca nome={a.name.split(" ")[0]} email={a.email} fixo={(await cookies()).get("tino_menu")?.value !== "solto"}>{children}<JanelaConfirmar /></Casca>; }
