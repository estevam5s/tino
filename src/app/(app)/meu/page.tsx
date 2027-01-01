import { Meu } from "@/components/tino/mais";
import { requireDono } from "@/lib/auth";
export const metadata = { title: "Meu Tino" };
export default async function P() { const a = await requireDono(); return <Meu nome={a.name.split(" ")[0]} />; }
