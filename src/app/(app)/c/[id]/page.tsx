import { notFound } from "next/navigation";
import type { Sessao } from "@/components/tino/base";
import { Conversa } from "@/components/tino/conversa";
import { requireDono } from "@/lib/auth";
import { motor } from "@/lib/motor";
export const metadata = { title: "Conversa" };
export default async function P({ params }: { params: Promise<{ id: string }> }) { await requireDono(); const { id } = await params; if (!/^ses_\w+$/.test(id)) notFound(); const s = await motor<{ data: Sessao }>(`/api/session/${id}`); if (!s) notFound(); return <Conversa key={id} inicial={s.data} nomeProjeto={s.data.location.directory.match(/^\/projetos\/p\/([a-z0-9-]+)$/)?.[1]} />; }
