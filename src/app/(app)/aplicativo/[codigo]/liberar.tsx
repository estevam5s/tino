"use client";
import { Check, Loader2 } from "lucide-react";
import { useState } from "react";
import { comConfirmacao } from "@/components/seguranca/confirmar";
import { responderApp } from "../acoes";
export function Liberar({ codigo, aparelho, ip, em }: { codigo: string; aparelho: string; ip: string; em: string }) {
  const [fim, setFim] = useState<"" | "sim" | "nao">(""), [erro, setErro] = useState(codigo ? "" : "Este código venceu ou já foi usado. Peça outro no aplicativo."), [indo, setIndo] = useState(false);
  const vai = async (sim: boolean) => { setIndo(true); setErro(""); const r = await comConfirmacao(() => responderApp(codigo, sim)).catch(() => ({ error: "Sem resposta do servidor. Tente de novo." })); if ("ok" in r && r.ok) setFim(sim ? "sim" : "nao"); else setErro(r.error ?? "Não deu certo. Tente de novo."); setIndo(false); };
  if (fim) return <div role="status"><span className="grid size-12 place-items-center rounded-[14px] bg-(--sol) text-[#17161a]"><Check className="size-6" /></span><h1 className="mt-5 text-[30px] font-medium leading-tight tracking-[-.035em]">{fim === "sim" ? "Aplicativo ligado" : "Pedido recusado"}</h1><p className="mt-2 text-(--t2)">{fim === "sim" ? "Volte para o aplicativo. Ele abre sozinho em alguns segundos." : "Ninguém entrou. Se não foi você que pediu, troque a senha em Ajustes."}</p></div>;
  return <><div><h1 className="text-[30px] font-medium leading-tight tracking-[-.035em]">Ligar este aparelho à sua conta?</h1><p className="mt-2 text-(--t2)">Permita só se você abriu o aplicativo agora e o código lá é igual a este.</p></div>
    {codigo && <section className="tn-cartao p-6"><p className="text-center font-mono text-[34px] font-semibold tracking-[.08em]">{codigo}</p><dl className="mt-5 grid gap-2 border-t border-(--linha) pt-4 text-[14.5px]">{[["Aparelho", aparelho], ["Endereço", ip], ["Pedido em", em]].map(([a, b]) => <div key={a} className="flex justify-between gap-4"><dt className="text-(--t3)">{a}</dt><dd className="min-w-0 truncate text-right">{b}</dd></div>)}</dl></section>}
    {erro && <p role="alert" className="rounded-[12px] bg-(--alerta-f) px-4 py-3 text-[14.5px] text-(--alerta)">{erro}</p>}
    {codigo && <div className="flex flex-wrap gap-2"><button type="button" disabled={indo} className="tn-b tn-b1 !h-11 !px-6" onClick={() => void vai(true)}>{indo && <Loader2 className="size-4 animate-spin" />}Permitir</button><button type="button" disabled={indo} className="tn-b !h-11 !px-6" onClick={() => void vai(false)}>Recusar</button></div>}
    <p className="text-[13.5px] text-(--t3)">O aplicativo usa as conversas, os arquivos e os modelos da conta. Ele não muda a senha nem a segurança. Fica ligado enquanto for usado e sai depois de 30 dias parado. Para desligar antes, vá em Ajustes, Onde a conta está aberta.</p></>;
}
