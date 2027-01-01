"use client";
import { BookOpen, Bot, Code2, PenLine, Search, Sparkle, X } from "lucide-react";
import { useRouter } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import { GRUPOS } from "@/lib/pedidos";
import { Olho } from "@/components/marca";
import { comeca, useTino } from "./base";
import { Compositor, MODOS, type Mao } from "./compositor";
const IC: Record<string, typeof Bot> = { pena: PenLine, livro: BookOpen, codigo: Code2, tela: Sparkle, lupa: Search, maquina: Bot };
export function Novo({ ola }: { ola: string }) {
  const { modelo, setModelo, modo, setModo } = useTino(), r = useRouter(), mao = useRef<Mao>(null), [g, setG] = useState(-1), grupo = GRUPOS[g];
  useEffect(() => { if (matchMedia("(hover: hover)").matches) mao.current?.foca(); }, []);
  return <div className="tn-rola flex h-full min-w-0 flex-1 flex-col overflow-y-auto" onDragOver={(e) => e.preventDefault()} onDrop={(e) => { e.preventDefault(); mao.current?.anexa(e.dataTransfer.files); }}><div className="mx-auto flex w-full max-w-[772px] flex-1 flex-col px-4 pb-10 pt-[clamp(84px,19vh,210px)]">
    <h1 className="tn-sobe mb-8 flex items-center justify-center gap-3.5 text-center text-[clamp(28px,4.2vw,40px)] font-medium leading-tight tracking-[-.035em]"><Olho className="size-[1.05em] shrink-0" />{ola}</h1>
    <div className="tn-sobe relative z-10" style={{ animationDelay: ".06s" }}><Compositor mao={mao} guarda="novo" cima={false} enviar={async (t, a) => { r.push(`/c/${await comeca(t, a, modelo, modo)}`); }} modelo={modelo} mudaModelo={setModelo} modo={modo} mudaModo={setModo} dica="Pergunte, peça um texto ou escreva / para ver os pedidos prontos" /></div>
    <div className="tn-sobe mt-5" style={{ animationDelay: ".12s" }}>{grupo ? <section aria-label={grupo.nome} className="tn-cartao p-1.5"><header className="flex items-center justify-between px-3 py-1.5 text-[13.5px] text-(--t3)">{grupo.nome}<button type="button" aria-label="Fechar" onClick={() => setG(-1)} className="tn-mudo grid size-8 place-items-center rounded-[9px]"><X className="size-4" /></button></header><ul>{grupo.pedidos.map((p) => <li key={p.nome}><button type="button" className="tn-item justify-between" onClick={() => { setModo(p.modo ?? "conversa"); mao.current?.poe(p.texto); setG(-1); }}>{p.titulo}<span className="text-[12.5px] text-(--t3)">{p.modo ? MODOS.find(([k]) => k === p.modo)![1] : `/${p.nome}`}</span></button></li>)}</ul></section>
      : <ul className="flex flex-wrap justify-center gap-2">{GRUPOS.map((x, i) => { const I = IC[x.icone]; return <li key={x.nome}><button type="button" onClick={() => setG(i)} className="tn-b !bg-transparent"><I className="size-4 text-(--t3)" />{x.nome}</button></li>; })}</ul>}</div></div></div>;
}
