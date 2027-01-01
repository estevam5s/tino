-- ttyai: site e painel. Idempotente.
alter table admins add column if not exists suspenso boolean not null default false;
create table if not exists mensagens (id bigserial primary key, nome text not null, email text not null, assunto text not null, texto text not null, lida boolean not null default false, em timestamptz not null default now());
create table if not exists baixadas (dia date not null, versao text not null, alvo text not null, n int not null default 1, primary key (dia, versao, alvo));
-- atalhos de pedido guardados no painel
create table if not exists modelos_pedido (id bigserial primary key, titulo text not null, texto text not null, usado int not null default 0, em timestamptz not null default now());
-- Tino 2.2: foto da conta e proteção de acesso. Colunas a mais não mudam nada na ttyai, que usa o mesmo banco.
create table if not exists admin_foto (admin_id int primary key references admins(id) on delete cascade, tipo text not null, dados bytea not null, em timestamptz not null default now());
alter table admin_security add column if not exists session_hours int not null default 12;
alter table admin_security add column if not exists max_sessions int not null default 0;
alter table sessions add column if not exists conferida_em timestamptz;
create table if not exists ip_bloqueados (ip text primary key, admin_id int references admins(id) on delete set null, em timestamptz not null default now());
-- Tino 2.3: aplicativos. A pessoa libera pelo navegador; o aplicativo nunca vê a senha.
create table if not exists app_pedidos (id bigserial primary key, codigo text not null, segredo_hash text not null unique, aparelho text not null, ip text, admin_id int references admins(id) on delete cascade, estado text not null default 'espera', expires_at timestamptz not null, em timestamptz not null default now());
create index if not exists app_pedidos_codigo on app_pedidos (codigo) where estado = 'espera';
create table if not exists app_baixadas (dia date not null, versao text not null, alvo text not null, n int not null default 1, primary key (dia, versao, alvo));
