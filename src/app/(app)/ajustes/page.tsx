import { Camadas } from "@/components/seguranca/camadas";
import { FotoConta } from "@/components/tino/foto";
import { Acesso, Exame, Historico } from "@/components/tino/protecao";
import { MudaTema } from "@/components/tino/tema";
import { requireDono } from "@/lib/auth";
import { q } from "@/lib/db";
import { ago, dateTime } from "@/lib/format";
import { versaoFoto } from "@/lib/foto";
import { aparelho, bloqueados, exame, historico, regras } from "@/lib/protecao";
import { chaves, estado } from "@/lib/seguranca";
import { encerrar } from "./acoes";
export const metadata = { title: "Ajustes" };
type S = { id: number; ip: string | null; user_agent: string | null; created_at: string; last_seen_at: string };
export default async function P() {
  const a = await requireDono();
  const [e, k, r, ips, p, h, foto, s] = await Promise.all([estado(a.id), chaves(a.id), regras(a.id), bloqueados(), exame(a.id), historico(a.id, a.email), versaoFoto(a.id),
    q<S>("select id, ip, user_agent, created_at, last_seen_at from sessions where admin_id=$1 and revoked_at is null and expires_at > now() order by last_seen_at desc", [a.id])]);
  const T = ({ id, children }: { id: string; children: string }) => <h2 id={id} className="mt-6 text-[20px] font-medium tracking-[-.02em]">{children}</h2>;
  return <div className="mx-auto grid w-full max-w-[860px] grid-cols-1 gap-5 px-4 pb-16 pt-16 sm:px-8 lg:pt-12"><h1 className="text-[30px] font-medium tracking-[-.035em]">Ajustes</h1>
    <section className="tn-cartao grid gap-5 p-5"><FotoConta nome={a.name} v={foto} /><div className="border-t border-(--linha) pt-4"><p className="font-medium">{a.name}</p><p className="text-[14px] text-(--t3)">{a.email}</p><p className="mt-2 text-[13.5px] text-(--t3)">É a mesma conta da ttyai: trocar a senha ou a segurança aqui vale para os dois. Chave de segurança e biometria só funcionam no endereço onde foram cadastradas; para entrar nos dois, ligue também o autenticador.</p></div></section>
    <section className="tn-cartao flex flex-wrap items-center justify-between gap-4 p-5"><div><h2 className="font-medium">Cores</h2><p className="text-[14px] text-(--t3)">Vale para este navegador.</p></div><MudaTema /></section>
    <T id="seguranca">Segurança</T><Exame p={p} /><div className="cb"><Camadas e={e} chaves={k} comSenha /></div><Acesso r={r} ips={ips} />
    <section className="tn-cartao p-5"><header className="mb-2 flex items-center justify-between gap-3"><h2 className="font-medium">Onde a conta está aberta</h2>{s.length > 1 && <form action={encerrar}><button className="tn-b !h-9">Sair dos outros</button></form>}</header><ul className="divide-y divide-(--linha)">{s.map((x) => <li key={x.id} className="flex items-center justify-between gap-3 py-2.5 text-[14px]"><span className="min-w-0"><b className="font-medium">{aparelho(x.user_agent)}</b>{x.id === a.session_id && ", este aqui"}<span className="block text-[12.5px] text-(--t3)">{x.ip}, aberta em {dateTime(x.created_at)}, usada {ago(x.last_seen_at)}</span></span>{x.id !== a.session_id && <form action={encerrar}><input type="hidden" name="id" value={x.id} /><button className="tn-b !h-9">Sair</button></form>}</li>)}</ul></section>
    <Historico l={h} /></div>;
}
