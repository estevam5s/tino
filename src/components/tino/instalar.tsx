"use client";
import { Download, X } from "lucide-react";
import Link from "next/link";
import { useEffect, useState, type ReactNode } from "react";
import { createPortal } from "react-dom";
import { link, mega, qualSistema, SISTEMAS, type Apps, type Sistema } from "@/lib/pacotes";
type Pedido = Event & { prompt: () => Promise<void> };
/** Oferece o aplicativo do sistema da pessoa; os outros ficam a um toque. Instalar pelo navegador continua como segunda opção. */
export function Instalar({ children, className, rotulo = "Instalar no computador" }: { children: ReactNode; className?: string; rotulo?: string }) {
  const [p, setP] = useState<Pedido | null>(null), [aberto, setAberto] = useState(false), [ja, setJa] = useState(false), [apps, setApps] = useState<Apps | null>(null), [s, setS] = useState<Sistema>("windows"), [x, setX] = useState("");
  useEffect(() => {
    setJa(matchMedia("(display-mode: standalone)").matches); setS(qualSistema(navigator.userAgent, navigator.maxTouchPoints));
    const f = (e: Event) => { e.preventDefault(); setP(e as Pedido); }; addEventListener("beforeinstallprompt", f); return () => removeEventListener("beforeinstallprompt", f);
  }, []);
  useEffect(() => {
    if (!aberto || apps) return;
    void fetch("/api/app/versao").then((r) => r.json()).then((v: Apps) => setApps(v)).catch(() => setApps({ versao: "", data: "", notas: [], pacotes: [] }));
    // só o Chrome e o Edge contam qual é o processador
    const u = (navigator as { userAgentData?: { getHighEntropyValues: (l: string[]) => Promise<{ architecture?: string }> } }).userAgentData; void u?.getHighEntropyValues(["architecture"]).then((v) => setX(v.architecture === "arm" ? "arm64" : "x64")).catch(() => null);
  }, [aberto, apps]);
  if (ja) return null;
  const d = SISTEMAS.find((y) => y.id === s)!, l = d.alvos.map(([a, n]) => ({ n, p: apps?.pacotes.find((y) => y.alvo === a) })).filter((y) => y.p), certo = l.find((y) => x && y.p!.alvo.includes(x)) ?? l[0];
  return <><button type="button" className={className} aria-label={rotulo} title={rotulo} onClick={() => setAberto(true)}>{children}</button>
    {aberto && createPortal(<dialog ref={(q) => { if (q && !q.open) q.showModal(); }} onClose={() => setAberto(false)} onClick={(e) => { if (e.target === e.currentTarget) setAberto(false); }} aria-label="Instalar o Tino" className="tn-solto m-auto max-h-[calc(100dvh-24px)] w-[min(560px,calc(100vw-24px))] overflow-y-auto p-6 backdrop:bg-black/50">
      <header className="flex items-start justify-between gap-3"><div><h2 className="text-[22px] font-medium tracking-[-.02em]">Instalar o Tino</h2><p className="mt-1 text-[14.5px] text-(--t3)">{apps?.versao ? `Aplicativo em C#, versão ${apps.versao}. A conta e as conversas são as mesmas do site.` : "A conta e as conversas são as mesmas do site."}</p></div><button type="button" aria-label="Fechar" onClick={() => setAberto(false)} className="grid size-9 shrink-0 place-items-center rounded-[10px] hover:bg-(--f2)"><X className="size-[18px]" /></button></header>
      <div role="group" aria-label="Sistema" className="mt-5 flex flex-wrap gap-1.5">{SISTEMAS.map((y) => <button key={y.id} type="button" aria-pressed={s === y.id} onClick={() => setS(y.id)} className="tn-pil">{y.nome}</button>)}</div>
      <div className="mt-5 min-h-[104px]">{!apps ? <p className="text-[14.5px] text-(--t3)">Procurando a versão mais nova.</p> : !certo ? <p className="text-[14.5px] text-(--t3)">O pacote deste sistema ainda não foi publicado.</p> : <><a href={link(certo.p!)} download className="tn-b tn-b1 !h-12 w-full !text-[15.5px]"><Download className="size-[18px]" />Baixar para {d.nome}<span className="font-normal opacity-70">{mega(certo.p!.bytes)}</span></a><p className="mt-2 text-[13px] text-(--t3)">{certo.n}. {d.precisa}.</p>{l.length > 1 && <ul className="mt-3 flex flex-wrap gap-x-4 gap-y-1.5 text-[13.5px]">{l.filter((y) => y !== certo).map((y) => <li key={y.p!.alvo}><a href={link(y.p!)} download className="underline underline-offset-4">{y.n}</a></li>)}</ul>}</>}</div>
      <ol className="mt-5 grid gap-2.5 border-t border-(--linha) pt-5 text-[14px] text-(--t2)">{d.passos.map((y, i) => <li key={y} className="grid grid-cols-[20px_1fr]"><span className="text-(--t3)">{i + 1}</span><span className="[overflow-wrap:anywhere]">{y}</span></li>)}</ol>
      <footer className="mt-5 flex flex-wrap items-center gap-x-4 gap-y-2 border-t border-(--linha) pt-4 text-[13.5px]">{p && <button type="button" className="tn-b !h-9" onClick={() => void p.prompt().then(() => { setP(null); setAberto(false); })}>Instalar pelo navegador</button>}<Link href="/baixar" className="underline underline-offset-4" onClick={() => setAberto(false)}>Todos os pacotes e como conferir</Link></footer></dialog>, document.body)}</>;
}
