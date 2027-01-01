import { notFound } from "next/navigation";
import { Projeto } from "@/components/tino/telas";
export const metadata = { title: "Projeto" };
export default async function P({ params }: { params: Promise<{ slug: string }> }) { const { slug } = await params; if (!/^[a-z0-9-]{1,60}$/.test(slug)) notFound(); return <Projeto slug={slug} />; }
