"use client";
import dynamic from "next/dynamic";
import { useEffect, useMemo, useState } from "react";
import { CORES, personagem } from "@/lib/avatar";
import { Olho } from "@/components/marca";

const Vivo = dynamic(async () => {
  const [{ Avatar }, { characterOf }] = await Promise.all([import("@bible-strong/avatar-react"), import("@bible-strong/avatar-core")]);
  return function Vivo({ cor, estado, rosto, tam, segue, para }: { cor: number; estado: string; rosto?: string; tam: number; segue?: boolean; para?: number }) {
    const c = useMemo(() => characterOf(personagem(CORES[cor] ?? CORES[0])), [cor]);
    return <Avatar character={c} state={estado} face={rosto} size={tam} followPointer={segue} settleAfterMs={para} ariaLabel="Tino" />;
  };
}, { ssr: false });

/** Cor escolhida em Meu Tino. Fica no navegador. */
export const CHAVE_COR = "tino_cor";
export function useCor() {
  const [cor, setCor] = useState(0);
  useEffect(() => {
    const le = () => { try { setCor(Math.min(CORES.length - 1, Math.max(0, Number(localStorage.getItem(CHAVE_COR)) || 0))); } catch {} };
    le(); addEventListener("tino-cor", le); return () => removeEventListener("tino-cor", le);
  }, []);
  return cor;
}
export const escolheCor = (i: number) => { try { localStorage.setItem(CHAVE_COR, String(i)); } catch {} dispatchEvent(new Event("tino-cor")); };

export function Boneco({ estado = "idle", rosto, tam = 96, segue, para, cor, className = "" }: { estado?: string; rosto?: string; tam?: number; segue?: boolean; para?: number; cor?: number; className?: string }) {
  const minha = useCor();
  return <span className={`relative inline-grid shrink-0 place-items-center ${className}`} style={{ width: tam, height: tam }}><Vivo cor={cor ?? minha} estado={estado} rosto={rosto} tam={tam} segue={segue} para={para} /><noscript><Olho className="size-full" /></noscript></span>;
}
