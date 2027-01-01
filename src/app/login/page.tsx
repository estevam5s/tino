import type { Metadata } from "next";
import Link from "next/link";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { COOKIE_ETAPA, currentAdmin } from "@/lib/auth";
import { q } from "@/lib/db";
import { estado, lerEtapa, metodosAceitos, type Tipo } from "@/lib/seguranca";
import { EntrarSemSenha, SegundaEtapa } from "@/components/seguranca/entrar";
import { Olho } from "@/components/marca";
import { LoginForm } from "./form";
export const metadata: Metadata = { title: "Entrar", robots: { index: false } };
export const dynamic = "force-dynamic";
export default async function LoginPage({ searchParams }: { searchParams: Promise<{ next?: string }> }) {
  if (await currentAdmin()) redirect("/novo");
  const { next } = await searchParams, destino = /^\/[\w.\/-]*$/.test(next ?? "") && !next!.startsWith("//") ? next! : "/novo";
  const etapa = await lerEtapa((await cookies()).get(COOKIE_ETAPA)?.value), formas = etapa ? metodosAceitos(await estado(etapa.admin_id)) : [];
  const tipos = etapa ? [] : (await q<{ kind: Tipo }>("select distinct k.kind from webauthn_keys k left join admin_security s on s.admin_id=k.admin_id where k.kind='yubikey' or not coalesce(s.require_key,false) order by k.kind desc")).map((x) => x.kind);
  return <div className="cb grid min-h-dvh grid-rows-[auto_1fr_auto] px-5 py-6"><Link href="/" className="flex w-fit items-center gap-2.5 text-[20px] font-semibold tracking-[-.03em]" aria-label="Tino, voltar ao começo"><Olho className="size-8" />Tino</Link>
    <main id="conteudo" tabIndex={-1} className="mx-auto w-full max-w-[400px] self-center py-10 outline-none"><h1 className="text-[32px] font-medium leading-tight tracking-[-.035em]">{etapa ? "Falta uma etapa" : "Entrar no Tino"}</h1><p className="mb-7 mt-2 text-[15px] text-(--t3)">{etapa ? "A senha está certa. Agora confirme que é você." : "Use a mesma conta do painel da ttyai."}</p>{etapa ? <SegundaEtapa formas={formas} destino={destino} /> : <><LoginForm next={destino} /><EntrarSemSenha tipos={tipos} destino={destino} /></>}</main>
    <p className="text-center text-[13px] text-(--t3)">Não há cadastro aberto. Perdeu a senha? <Link href="/suporte?assunto=acesso" className="text-(--t1) underline underline-offset-4">Escreva para o suporte</Link>.</p></div>;
}
