"use server";
import { confirmada, requireDono } from "@/lib/auth";
import { acharPedido, limpaCodigo, responder } from "@/lib/aplicativo";
import { estado, temSegunda } from "@/lib/seguranca";
/** Liberar um aparelho por 30 dias é ação sensível: quem tem segunda etapa confirma de novo. */
export async function responderApp(codigo: string, sim: boolean): Promise<{ ok?: true; error?: string; confirmar?: boolean }> {
  const a = await requireDono(), c = limpaCodigo(codigo), p = c && (await acharPedido(c)); if (!p) return { error: "Este código venceu ou já foi usado. Peça outro no aplicativo." };
  if (sim && temSegunda(await estado(a.id)) && !(await confirmada(a.session_id))) return { error: "Confirme que é você para continuar.", confirmar: true };
  return (await responder(p.id, a.id, sim)) ? { ok: true } : { error: "Este código venceu ou já foi usado. Peça outro no aplicativo." };
}
