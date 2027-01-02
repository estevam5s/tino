#!/bin/bash
# Publica o Tino: compila no Mac, envia só o resultado, prova a imagem ao lado e troca o contêiner.
# Uso: deploy/deploy.sh, de uma cópia fora do HD exFAT, com as dependências instaladas (npm ci). Motor e Ollama: deploy/motor.sh.
# Volta: na VPS, docker tag tino:anterior tino:1 e recriar com o mesmo docker run.
set -euo pipefail
cd "$(dirname "$0")/.."
N=tino; HOST=${VPS_HOST:-root@77.216.203.35}; KEY=${VPS_KEY:-$HOME/.ssh/nexodesk-vps}; SSH="ssh -i $KEY -o BatchMode=yes"
[ -e .env.local ] && { echo "Tire o .env.local desta cópia: ele entraria na compilação."; exit 1; }
APP_URL=https://tino.77-216-203-35.sslip.io npx next build
P=.next/standalone
rm -rf .next/standalone/testes .next/standalone/docs .next/standalone/apps;   # os aplicativos vão por apps/publicar.sh
cp -R .next/static "$P/.next/static"; cp -R public sql scripts "$P/"; cp Dockerfile "$P/"
COPYFILE_DISABLE=1 tar --no-xattrs --no-mac-metadata --exclude '.env*' --exclude '._*' --exclude '@img' -czf - -C "$P" . | $SSH "$HOST" "docker build -q --pull=false -t $N:nova -"
$SSH "$HOST" "set -e; umask 077; mkdir -p /opt/$N/apps; chmod 755 /opt/$N/apps
  # mesma conta da ttyai: banco e chave de cifra vêm de lá; a senha do motor vem do motor
  [ -f /opt/$N/.env ] || { grep -E '^(DATABASE_URL|CRED_KEY)=' /opt/ttyai/.env; echo APP_URL=https://tino.77-216-203-35.sslip.io; echo TTYAI_URL=http://tino-motor:4096; echo OLLAMA_URL=http://ollama:11434; sed -n 's/^TTYAI_PASSWORD=/TTYAI_SENHA=/p' /opt/$N/motor.env; } > /opt/$N/.env
  sobe() { docker rm -f \$1 >/dev/null 2>&1 || true; docker run -d --name \$1 --restart unless-stopped --env-file /opt/$N/.env --network supabase_supabase_default --memory 384m --cpus 0.7 --read-only -v /opt/$N/apps:/apps:ro --tmpfs /tmp:size=64m --tmpfs /app/.next/cache:size=64m,uid=1000 --cap-drop ALL --security-opt no-new-privileges $N:\$2 >/dev/null; docker network connect tino-net \$1; }
  prova() { for i in \$(seq 1 20); do sleep 2; docker exec \$1 node -e \"Promise.all(['/healthz','/','/login'].map(p=>fetch('http://127.0.0.1:3000'+p).then(r=>r.ok))).then(r=>process.exit(r.every(Boolean)?0:1),()=>process.exit(1))\" && return 0; done; return 1; }
  sobe $N-prova nova; prova $N-prova || { docker logs --tail 20 $N-prova; docker rm -f $N-prova >/dev/null; echo 'a imagem nova não passou; nada foi trocado'; exit 1; }
  docker rm -f $N-prova >/dev/null; docker tag $N:1 $N:anterior 2>/dev/null || true; docker tag $N:nova $N:1; docker rmi $N:nova >/dev/null
  sobe $N 1; docker network connect easypanel $N; prova $N && echo no ar"
scp -q -i "$KEY" -o BatchMode=yes "deploy/zz-$N.yaml" "$HOST:/etc/easypanel/traefik/config/zz-$N.yaml"
