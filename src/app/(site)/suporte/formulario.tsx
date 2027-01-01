"use client";
import { startTransition, useActionState } from "react";
import { Loader2 } from "lucide-react";
import { enviar } from "./acao";
import { ASSUNTOS } from "./assuntos";
export function Formulario({ assunto }: { assunto?: string }) {
  const [r, f, p] = useActionState(enviar, undefined);
  if (r?.ok) return <div className="tn-cartao p-8" role="status"><h2 className="text-[22px] font-medium">Mensagem recebida</h2><p className="mt-3 text-[var(--t2)]">Estevam lê e responde pelo e-mail que você deixou, em até cinco dias úteis.</p></div>;
  const L = "grid gap-1.5 text-[14.5px] font-medium";
  return <form action={f} onSubmit={(e) => { e.preventDefault(); const d = new FormData(e.currentTarget); startTransition(() => f(d)); }} className="tn-cartao grid gap-5 p-6 sm:p-8"><div className="grid gap-5 sm:grid-cols-2"><label className={L}>Nome<input name="nome" required maxLength={90} autoComplete="name" className="tn-campo font-normal" /></label><label className={L}>E-mail<input name="email" type="email" required maxLength={160} autoComplete="email" className="tn-campo font-normal" /></label></div><label className={L}>Assunto<select name="assunto" defaultValue={assunto ?? ASSUNTOS[0]} className="tn-campo font-normal">{ASSUNTOS.map((a) => <option key={a}>{a}</option>)}</select></label><label className={L}>Mensagem<textarea name="texto" required minLength={12} maxLength={4000} rows={7} className="tn-campo font-normal" placeholder="Se for um erro, diga o que você fez e o que apareceu na tela." /></label><input name="site" tabIndex={-1} autoComplete="off" aria-hidden="true" className="absolute -left-[9999px]" />{r?.erro && <p role="alert" className="text-[15px] font-medium text-[var(--alerta)]">{r.erro}</p>}<div className="flex flex-wrap items-center gap-4"><button disabled={p} className="tn-b tn-b1 !h-11 !px-6">{p && <Loader2 size={16} className="animate-spin" />}Enviar</button><span className="text-[13.5px] text-[var(--t3)]">Não mande senha nem chave.</span></div></form>;
}
