"use client";
import { ChevronRight, Code2, FolderClosed, Globe, Lightbulb, MonitorDown, Plug, Table2 } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import { FERRAMENTAS, ferramenta } from "@/lib/ferramentas";
import { Boneco } from "./avatar";
import { comeca, P_PROJETOS, useSolto, useTino } from "./base";
import { Compositor, type Mao } from "./compositor";
import { IconeF } from "./icones";
import { Instalar } from "./instalar";
import { lista } from "./telas";

const SOLTOS: [string, string, string, typeof Globe][] = [["Página da web", "app", "Crie uma página da web completa sobre ___.", Globe], ["Entender um código", "conversa", "Explique o que este código faz e aponte erros e riscos.\n\n```\n\n```", Code2], ["Tabela comparativa", "pesquisa", "Compare ___ e ___ em uma tabela: preço, vantagens, limites e para quem serve. Cite as fontes.", Table2]];

export function Novo({ ola }: { ola: string }) {
  const { modelo, setModelo, modo, setModo, modelos } = useTino(), r = useRouter(), mao = useRef<Mao>(null), fila = useRef<HTMLUListElement>(null), f = ferramenta(modo);
  const [projs, setProjs] = useState<string[]>([]), [projeto, setProjeto] = useState(""), [fim, setFim] = useState(false), [oi, setOi] = useState("waking"), solto = useSolto();
  useEffect(() => {
    const q = new URLSearchParams(location.search), m = q.get("modo"), t = q.get("texto");
    if (m && (ferramenta(m) || ["pesquisa", "agente", "conversa"].includes(m))) setModo(m);
    if (t) setTimeout(() => mao.current?.poe(t.slice(0, 4000)), 60); else if (matchMedia("(hover: hover)").matches) mao.current?.foca();
    if (q.size) history.replaceState(null, "", "/novo");
    void lista(P_PROJETOS).then((x) => setProjs(x.filter((y) => y.type === "directory").map((y) => y.path.replace(/\/$/, ""))));
  }, [setModo]);
  return <div className="tn-rola flex h-full min-w-0 flex-1 flex-col overflow-y-auto" onDragOver={(e) => e.preventDefault()} onDrop={(e) => { e.preventDefault(); mao.current?.anexa(e.dataTransfer.files); }}>
    <div className="flex h-14 shrink-0 items-center justify-end px-4"><Instalar rotulo="Instalar o Tino no computador" className="tn-b !h-9 !border-transparent !bg-(--f2)"><MonitorDown className="size-4" /><span className="max-sm:hidden">Instalar no computador</span></Instalar></div>
    <div className="mx-auto flex w-full max-w-[800px] flex-1 flex-col justify-center px-4 pb-8 pt-4">
      <div className="mb-7 flex flex-col items-center"><button type="button" aria-label="Fazer carinho no Tino" onClick={() => { setOi("laughing"); setTimeout(() => setOi("idle"), 2600); }} className="tn-toca rounded-full"><Boneco estado={f ? "curious" : oi} tam={118} segue /></button><h1 className="mt-3 text-center text-[clamp(25px,3.4vw,34px)] font-medium leading-tight tracking-[-.035em]">{ola}</h1></div>
      <div className="relative z-10"><Compositor mao={mao} guarda="novo" cima={false} enviar={async (t, a) => { r.push(`/c/${await comeca(t, a, modelo, modo, projeto ? `${P_PROJETOS}/${projeto}` : undefined, modelos)}`); }} modelo={modelo} mudaModelo={setModelo} modo={modo} mudaModo={setModo} dica="Pergunte qualquer coisa" />
        <div className="tn-faixa"><div ref={solto.caixa} className="relative min-w-0"><button type="button" aria-haspopup="menu" aria-expanded={solto.aberto} onClick={() => solto.setAberto(!solto.aberto)} className="tn-faixa-b"><FolderClosed className="size-4 shrink-0" /><span className="truncate">{projeto ? projeto.replaceAll("-", " ") : "Selecionar projeto"}</span></button>{solto.aberto && <div role="menu" className="tn-solto tn-rola absolute left-0 top-full z-40 mt-2 max-h-[260px] w-[250px] overflow-y-auto p-1.5">{projeto && <button type="button" role="menuitem" className="tn-item" onClick={() => { setProjeto(""); solto.setAberto(false); }}>Sem projeto</button>}{projs.map((x) => <button key={x} type="button" role="menuitemradio" aria-checked={x === projeto} className="tn-item aria-checked:bg-(--f2)" onClick={() => { setProjeto(x); solto.setAberto(false); }}><FolderClosed className="size-4 shrink-0 text-(--t3)" /><span className="truncate">{x.replaceAll("-", " ")}</span></button>)}<Link href="/projetos?novo=1" role="menuitem" className="tn-item text-(--t3)">Criar um projeto</Link></div>}</div><Link href="/plugins" className="tn-faixa-b"><Plug className="size-4" />Plugins</Link></div></div>
      {f ? <section aria-label={`Ideias para ${f.nome}`} className="mt-5"><h2 className="mb-2 px-1 text-[13.5px] text-(--t3)">{f.curto}</h2><ul className="grid gap-2 sm:grid-cols-2">{f.exemplos.map(([n, t]) => <li key={n}><button type="button" onClick={() => mao.current?.poe(t)} className="tn-cartao h-full w-full p-4 text-left hover:border-(--linha2)"><b className="block text-[14.5px] font-medium">{n}</b><span className="mt-1 line-clamp-2 block text-[13px] leading-snug text-(--t3)">{t}</span></button></li>)}</ul></section>
        : <div className="relative mt-5"><ul ref={fila} onScroll={(e) => { const x = e.currentTarget; setFim(x.scrollLeft + x.clientWidth >= x.scrollWidth - 8); }} className="tn-fila">{FERRAMENTAS.map((x) => <li key={x.id}><button type="button" onClick={() => { setModo(x.id); mao.current?.foca(); }} className="tn-ficha"><IconeF n={x.icone} className="size-4" />{x.nome}</button></li>)}{SOLTOS.map(([n, m, t, I]) => <li key={n}><button type="button" className="tn-ficha" onClick={() => { setModo(m); mao.current?.poe(t); }}><I className="size-4" />{n}</button></li>)}</ul>{!fim && <button type="button" aria-label="Ver mais atalhos" onClick={() => fila.current?.scrollBy({ left: 280, behavior: "smooth" })} className="tn-seta-fila"><ChevronRight className="size-4" /></button>}</div>}
    </div>
    <Link href="/inspiracao" className="mx-auto flex items-center gap-2 px-4 pb-6 text-[13.5px] text-(--t3) hover:text-(--t1)"><Lightbulb className="size-4" />Explorar inspirações</Link></div>;
}
