"use client";
import { useActionState, useState } from "react";
import { Eye, EyeOff, Loader2 } from "lucide-react";
import { loginAction } from "./actions";

const CAIXA = "ent-campo";
export function LoginForm({ next }: { next?: string }) {
  const [state, action, pending] = useActionState(loginAction, undefined), [show, setShow] = useState(false), [email, setEmail] = useState("");
  return (
    <form action={action} className="space-y-5">
      <input type="hidden" name="next" value={next ?? ""} />
      <label className={CAIXA}><input id="email" name="email" type="email" autoComplete="username" required value={email} onChange={(e) => setEmail(e.target.value)} placeholder="voce@exemplo.com" /><span>E-mail</span></label>
      <div className={CAIXA}><input id="password" name="password" type={show ? "text" : "password"} autoComplete="current-password" required aria-label="Senha" placeholder="Sua senha" /><label htmlFor="password">Senha</label>
        <button type="button" onClick={() => setShow(!show)} aria-label={show ? "Esconder senha" : "Mostrar senha"} className="-mr-2 grid size-10 shrink-0 place-items-center rounded-[8px] text-(--t3) hover:text-(--t1)">{show ? <EyeOff className="size-[18px]" /> : <Eye className="size-[18px]" />}</button></div>
      {state?.error && <p role="alert" className="rounded-[10px] bg-(--alerta-f) px-4 py-3 text-[14.5px] text-(--alerta)">{state.error}</p>}
      <button disabled={pending} className="ent-manda">{pending && <Loader2 className="size-5 animate-spin" />}Entrar</button>
    </form>
  );
}
