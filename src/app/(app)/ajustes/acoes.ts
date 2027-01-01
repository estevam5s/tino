"use server";
import { revalidatePath } from "next/cache";
import { audit, requireDono } from "@/lib/auth";
import { q } from "@/lib/db";
export async function encerrar(fd: FormData) { const a = await requireDono(), id = Number(fd.get("id")) || null; await q(id ? "update sessions set revoked_at=now() where admin_id=$1 and id=$2" : "update sessions set revoked_at=now() where admin_id=$1 and id<>$2 and revoked_at is null", [a.id, id ?? a.session_id]); await audit(a.id, "encerrar_sessao", String(id ?? "outras")); revalidatePath("/ajustes"); }
