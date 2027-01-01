"use client";
import { useState } from "react";
import { Boneco } from "@/components/tino/avatar";
const R: [string, string, string, string][] = [["thinking", "approving", "Pensando", "Enquanto o modelo raciocina, antes da primeira palavra."], ["searching", "surprised", "Procurando", "Quando abre a internet. Cada busca aparece na conversa."], ["coding", "celebrate", "Trabalhando", "Ao criar arquivo ou rodar comando no computador isolado."]];
/** Passe o mouse ou toque: ele muda de expressão. */
export function Rostos() {
  const [em, setEm] = useState(-1);
  return <ul className="grid gap-4 md:grid-cols-3">{R.map(([a, b, n, d], i) => <li key={n} className="sob"><button type="button" onPointerEnter={() => setEm(i)} onPointerLeave={() => setEm(-1)} onClick={() => setEm(em === i ? -1 : i)} className="st-cartao w-full text-left"><span className="grid h-[260px] place-items-center bg-[#151515]"><Boneco tam={168} cor={[0, 1, 3][i]} estado={em === i ? b : a} segue /></span><span className="block p-5"><b className="m block text-[17px] font-medium text-white">{n}</b><span className="mt-1 block text-[14.5px] leading-snug text-(--t3)">{d}</span></span></button></li>)}</ul>;
}
export const Dono = () => <Boneco tam={124} cor={0} estado="waking" segue />;
export const Perdido = () => <Boneco tam={170} cor={0} estado="confused" segue />;
