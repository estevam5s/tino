#!/bin/bash
# Sobe o Ollama e o motor do Tino (a ttyai, com configuração própria) na VPS. Nenhum dos dois tem porta pública nem alcança os bancos.
# Uso: deploy/motor.sh. A base ttyai-cli:1 vem de ttyai-site/deploy/cli/deploy.sh; aqui entram as bibliotecas de Word, Excel e dados.
# Volta: docker tag tino-motor:anterior tino-motor:1 e recriar com o mesmo docker run.
set -euo pipefail
cd "$(dirname "$0")"; HOST=${VPS_HOST:-root@77.216.203.35}; SSH="ssh -i ${VPS_KEY:-$HOME/.ssh/nexodesk-vps} -o BatchMode=yes"
$SSH "$HOST" "docker tag tino-motor:1 tino-motor:anterior 2>/dev/null || true; docker build -q --pull=false -t tino-motor:1 -" < Dockerfile.motor
$SSH "$HOST" "cat > /tmp/tino.json" < ttyai.json
$SSH "$HOST" 'set -e; umask 077
  docker network inspect tino-net >/dev/null 2>&1 || docker network create tino-net >/dev/null
  mkdir -p /opt/tino/ollama /opt/tino/motor/config/ttyai /opt/tino/projetos
  [ -f /opt/tino/motor.env ] || { printf "TTYAI_PASSWORD=%s\n" "$(openssl rand -hex 24)"; grep ^NVIDIA_API_KEY= /opt/ttyai/cli.env; } > /opt/tino/motor.env
  mv /tmp/tino.json /opt/tino/motor/config/ttyai/ttyai.json; chown -R 1000:1000 /opt/tino/motor /opt/tino/projetos
  # sem LLAMA_ARG_THREADS ele abre 8 linhas de execução dentro de 4 processadores e fica muito lento
  docker ps --format "{{.Names}}" | grep -qx ollama || docker run -d --name ollama --restart unless-stopped --network tino-net --memory 5g --memory-swap 5g --cpuset-cpus 4-7 --cpu-shares 256 --pids-limit 512 -e LLAMA_ARG_THREADS=4 -e LLAMA_ARG_THREADS_BATCH=4 -e OLLAMA_KEEP_ALIVE=5m -e OLLAMA_MAX_LOADED_MODELS=1 -e OLLAMA_NUM_PARALLEL=1 -e OLLAMA_CONTEXT_LENGTH=8192 -v /opt/tino/ollama:/root/.ollama --security-opt no-new-privileges ollama/ollama:latest >/dev/null
  docker rm -f tino-motor >/dev/null 2>&1 || true
  docker run -d --name tino-motor --restart unless-stopped --env-file /opt/tino/motor.env --network tino-net --memory 1536m --memory-swap 1536m --cpus 1.5 --pids-limit 512 -v /opt/tino/motor:/dados -v /opt/tino/projetos:/projetos --tmpfs /tmp:size=512m,exec --cap-drop ALL --security-opt no-new-privileges tino-motor:1 >/dev/null
  for i in $(seq 1 20); do sleep 2; s=$(docker inspect -f "{{.State.Health.Status}}" tino-motor); [ "$s" = healthy ] && break; done; echo "motor: $s"'
