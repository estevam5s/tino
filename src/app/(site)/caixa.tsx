"use client";
import { ArrowUp } from "lucide-react";
import { useRouter } from "next/navigation";
import { useState } from "react";
/** Caixa da página inicial: guarda o que a pessoa escreveu e leva para dentro, onde o texto já está esperando. */
export function Caixa() {
  const [t, setT] = useState(""), r = useRouter(), vai = (x: string) => { try { if (x.trim()) sessionStorage.setItem("tino_r_novo", x); } catch {} r.push("/novo"); };
  return <form onSubmit={(e) => { e.preventDefault(); vai(t); }} className="rounded-[18px] border border-white/[.16] bg-[#121212] text-left transition-colors focus-within:border-white/40"><textarea value={t} rows={3} maxLength={8000} aria-label="Mensagem" placeholder="Manda uma difícil" onChange={(e) => setT(e.target.value)} onKeyDown={(e) => { if (e.key === "Enter" && !e.shiftKey && !e.nativeEvent.isComposing) { e.preventDefault(); vai(t); } }} className="block w-full resize-none bg-transparent px-5 pt-5 text-[16.5px] leading-[1.55] text-white outline-none placeholder:text-white/50" /><div className="flex items-center justify-between gap-3 p-3 pl-5"><span className="text-[13px] text-(--t3)">O texto espera por você depois de entrar</span><button aria-label="Entrar e enviar" className="grid size-9 place-items-center rounded-full bg-white/20 text-white transition-colors hover:bg-white hover:text-black"><ArrowUp className="size-[18px]" strokeWidth={2.4} /></button></div></form>;
}
