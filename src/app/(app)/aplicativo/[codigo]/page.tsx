import { acharPedido, limpaCodigo } from "@/lib/aplicativo";
import { requireDono } from "@/lib/auth";
import { dateTime } from "@/lib/format";
import { Liberar } from "./liberar";
export const metadata = { title: "Ligar o aplicativo" };
export default async function P({ params }: { params: Promise<{ codigo: string }> }) {
  await requireDono(); const c = limpaCodigo(decodeURIComponent((await params).codigo)), p = c ? await acharPedido(c) : null;
  return <div className="mx-auto grid min-h-[calc(100dvh-60px)] w-full max-w-[520px] content-center gap-5 px-4 py-16 sm:px-8"><Liberar codigo={p?.codigo ?? ""} aparelho={p?.aparelho.replace("Aplicativo do Tino em ", "") ?? ""} ip={p?.ip ?? ""} em={p ? dateTime(p.em) : ""} /></div>;
}
