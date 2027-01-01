"use client";
import { useEffect, useState, type ReactNode } from "react";
type Pedido = Event & { prompt: () => Promise<void> };
/** Instala o Tino como aplicativo. Sem suporte no navegador, mostra como fazer pelo menu dele. */
export function Instalar({ children, className, rotulo = "Instalar no computador" }: { children: ReactNode; className?: string; rotulo?: string }) {
  const [p, setP] = useState<Pedido | null>(null), [ajuda, setAjuda] = useState(false), [ja, setJa] = useState(false);
  useEffect(() => {
    setJa(matchMedia("(display-mode: standalone)").matches);
    const f = (e: Event) => { e.preventDefault(); setP(e as Pedido); }; addEventListener("beforeinstallprompt", f); return () => removeEventListener("beforeinstallprompt", f);
  }, []);
  if (ja) return null;
  return <><button type="button" className={className} aria-label={rotulo} title={rotulo} onClick={() => { if (p) void p.prompt().then(() => setP(null)); else setAjuda(true); }}>{children}</button>
    {ajuda && <dialog ref={(d) => { if (d && !d.open) d.showModal(); }} onClose={() => setAjuda(false)} onClick={(e) => { if (e.target === e.currentTarget) setAjuda(false); }} aria-label="Instalar o Tino" className="tn-solto m-auto w-[min(440px,calc(100vw-24px))] p-6 backdrop:bg-black/50"><h2 className="text-[20px] font-medium tracking-[-.02em]">Instalar o Tino</h2><dl className="mt-4 grid gap-3 text-[15px]"><div><dt className="font-medium">Chrome ou Edge</dt><dd className="text-(--t2)">Menu do navegador, Transmitir, salvar e compartilhar, Instalar página como app.</dd></div><div><dt className="font-medium">Safari no Mac</dt><dd className="text-(--t2)">Arquivo, Adicionar ao Dock.</dd></div><div><dt className="font-medium">iPhone ou iPad</dt><dd className="text-(--t2)">Compartilhar, Adicionar à Tela de Início.</dd></div></dl><form method="dialog" className="mt-6"><button className="tn-b tn-b1">Entendi</button></form></dialog>}</>;
}
