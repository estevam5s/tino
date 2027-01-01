import "server-only";
import { one } from "./db";
/** Muda a cada troca de foto; nulo quando não há. */
export const versaoFoto = async (admin: number) => (await one<{ v: string }>("select extract(epoch from em)::bigint::text as v from admin_foto where admin_id=$1", [admin]))?.v ?? null;
