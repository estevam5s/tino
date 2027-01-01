import type { Metadata } from "next";
import { MonitorDown } from "lucide-react";
import Link from "next/link";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { COOKIE_ETAPA, currentAdmin } from "@/lib/auth";
import { q } from "@/lib/db";
import { estado, lerEtapa, metodosAceitos, type Tipo } from "@/lib/seguranca";
import { EntrarSemSenha, SegundaEtapa } from "@/components/seguranca/entrar";
import { Olho } from "@/components/marca";
import { Cena } from "./cena";
import { LoginForm } from "./form";
export const metadata: Metadata = { title: "Entrar", robots: { index: false } };
export const dynamic = "force-dynamic";
export default async function LoginPage({ searchParams }: { searchParams: Promise<{ next?: string }> }) {
  if (await currentAdmin()) redirect("/novo");
  const { next } = await searchParams, destino = /^\/[\w.\/-]*$/.test(next ?? "") && !next!.startsWith("//") ? next! : "/novo";
  const etapa = await lerEtapa((await cookies()).get(COOKIE_ETAPA)?.value), formas = etapa ? metodosAceitos(await estado(etapa.admin_id)) : [];
  const tipos = etapa ? [] : (await q<{ kind: Tipo }>("select distinct k.kind from webauthn_keys k left join admin_security s on s.admin_id=k.admin_id where k.kind='yubikey' or not coalesce(s.require_key,false) order by k.kind desc")).map((x) => x.kind);
  return <div className="cb ent min-h-dvh p-3"><div className="grid min-h-[calc(100dvh-1.5rem)] grid-cols-1 gap-3 lg:grid-cols-[.94fr_1.06fr]">
    <div className="ent-folha"><Link href="/" className="flex w-fit items-center gap-2.5 text-[20px] font-semibold tracking-[-.03em]" aria-label="Tino, voltar ao começo"><Olho className="size-8" />Tino</Link>
      <main id="conteudo" tabIndex={-1} className="mx-auto w-full min-w-0 max-w-[560px] self-center py-12 outline-none"><h1 className="text-[34px] font-medium leading-[1.05] tracking-[-.04em] sm:text-[42px] xl:text-[50px]">{etapa ? "Falta uma etapa" : "Entrar no Tino"}</h1><p className="mt-3 text-[18px] leading-snug text-(--t3) sm:text-[21px]">{etapa ? "A senha está certa. Agora confirme que é você." : "Com a mesma conta do painel da ttyai."}</p>
        <div className="mt-10">{etapa ? <SegundaEtapa formas={formas} destino={destino} /> : <>{tipos.length > 0 && <><EntrarSemSenha tipos={tipos} destino={destino} /><p className="my-8 text-center text-[16px] text-(--t3)">ou</p></>}<LoginForm next={destino} /></>}</div>
        <p className="mt-8 text-[14px] text-(--t3)">Não há cadastro aberto. Perdeu a senha? <Link href="/suporte?assunto=acesso" className="text-(--t1) underline underline-offset-4">Escreva para o suporte</Link>.</p></main>
      <nav aria-label="Documentos" className="flex flex-wrap gap-x-5 gap-y-1 text-[13px] text-(--t3)"><Link href="/legal/termos" className="py-1 hover:text-(--t1)">Termos de uso</Link><Link href="/legal/privacidade" className="py-1 hover:text-(--t1)">Privacidade</Link><Link href="/seguranca" className="py-1 hover:text-(--t1)">Segurança</Link></nav></div>
    <aside className="ent-cena"><Cena /><i aria-hidden="true" className="absolute inset-0 bg-[linear-gradient(100deg,rgb(18_18_17/.82)_35%,rgb(18_18_17/.15)_85%)]" /><div className="relative z-10 flex h-full w-full flex-col justify-between gap-10"><p className="max-w-[620px] text-[44px] font-medium leading-[.98] tracking-[-.05em] text-white xl:text-[62px]">A conversa é sua.<br />O modelo, você escolhe.</p><Link href="/baixar" className="ent-baixa"><MonitorDown className="size-5 shrink-0" />Instalar no computador ou no celular</Link></div></aside></div></div>;
}
