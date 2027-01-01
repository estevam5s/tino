"use client";
import { ArrowUp } from "lucide-react";
import { useRouter } from "next/navigation";
import { useRef, useState } from "react";
/** Caixa da página inicial: guarda o que a pessoa escreveu e leva para dentro, onde o texto já está esperando. */
const IDEIAS: [string, string][] = [["Escrever um e-mail", "Escreva um e-mail curto e educado para remarcar uma reunião. Me dê duas versões, uma formal e uma próxima."], ["Explicar do zero", "Explique como funciona a memória do computador para quem nunca ouviu falar. Comece por um exemplo do dia a dia."], ["Fazer um jogo", "Crie um jogo da memória com animais em um único arquivo HTML, que funcione com mouse, toque e teclado."], ["Resolver um erro", "Estou com um erro no meu código. Me faça as perguntas que você precisa para achar a causa."]];
export function Caixa() {
  const [t, setT] = useState(""), r = useRouter(), a = useRef<HTMLTextAreaElement>(null), vai = (x: string) => { try { if (x.trim()) sessionStorage.setItem("tino_r_novo", x); } catch {} r.push("/novo"); };
  return <><form onSubmit={(e) => { e.preventDefault(); vai(t); }} className="tn-caixa text-left"><textarea ref={a} value={t} rows={3} maxLength={8000} aria-label="Mensagem" placeholder="Pergunte alguma coisa" onChange={(e) => setT(e.target.value)} onKeyDown={(e) => { if (e.key === "Enter" && !e.shiftKey && !e.nativeEvent.isComposing) { e.preventDefault(); vai(t); } }} className="block w-full resize-none bg-transparent px-5 pt-5 text-[17px] leading-[1.55] outline-none" /><div className="flex items-center justify-between gap-3 p-3 pl-5"><span className="text-[13.5px] text-(--t3)">Para enviar, é preciso entrar</span><button aria-label="Entrar e enviar" className="tn-manda"><ArrowUp className="size-[18px]" strokeWidth={2.4} /></button></div></form>
    <ul className="mt-5 flex flex-wrap justify-center gap-2">{IDEIAS.map(([n, x]) => <li key={n}><button type="button" className="tn-b !bg-transparent" onClick={() => { setT(x); a.current?.focus(); }}>{n}</button></li>)}</ul></>;
}
