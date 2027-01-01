#!/bin/bash
# Leva os pacotes de uma montagem do GitHub para a VPS. Uso: apps/publicar.sh MONTAGEM [MONTAGEM...]   (SO_LOCAL=pasta só prepara)
# Com mais de uma, o pacote repetido vale o da última: serve para refazer um sistema só.
# Troca apps.json por último: quem estiver baixando a versão anterior não perde o arquivo.
set -euo pipefail; cd "$(dirname "$0")"; [ $# -gt 0 ]; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT; V=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props)
mkdir "$T/p"; for R in "$@"; do gh run download "$R" -R estevam5s/tino -p 'pacote-*' -D "$T/b$R"; find "$T/b$R" -type f -name "Tino-$V-*" -exec mv -f {} "$T/p/" \;; done
python3 - "$T/p" "$V" novidades.txt <<'P'
import sys,os,json,hashlib,datetime
d,v,n=sys.argv[1:]; alvos=["windows-x64","windows-arm64","macos-arm64","macos-x64","linux-x64-deb","linux-arm64-deb","linux-x64","linux-arm64","android","ios"]; r={}
for a in os.listdir(d):
    b,e=os.path.splitext(a[len(f"Tino-{v}-"):]); r[{"iphone":"ios"}.get(b,b)+("-deb" if e==".deb" else "")]={"arquivo":a,"sha256":hashlib.file_digest(open(f"{d}/{a}","rb"),"sha256").hexdigest()}
falta=[a for a in alvos if a not in r]
if falta: sys.exit("Falta pacote: "+", ".join(falta))
json.dump({"versao":v,"data":datetime.date.today().isoformat(),"notas":[l.strip() for l in open(n) if l.strip()],"pacotes":[{"alvo":a,**r[a]} for a in alvos]},open(f"{d}/apps.json","w"),ensure_ascii=False,indent=1)
P
ls -la "$T/p"; if [ -n "${SO_LOCAL:-}" ]; then mkdir -p "$SO_LOCAL"; cp "$T/p/"* "$SO_LOCAL/"; exit; fi
H=root@77.216.203.35; export RSYNC_RSH="ssh -i $HOME/.ssh/nexodesk-vps -o BatchMode=yes"
rsync -t --chmod=F644 "$T"/p/Tino-* $H:/opt/tino/apps/; rsync -t --chmod=F644 "$T/p/apps.json" $H:/opt/tino/apps/apps.json.novo
# confere as somas lá e guarda só a versão atual e a anterior
$RSYNC_RSH $H 'set -e; cd /opt/tino/apps; python3 -c "
import json,hashlib
for p in json.load(open(\"apps.json.novo\"))[\"pacotes\"]: assert hashlib.sha256(open(p[\"arquivo\"],\"rb\").read()).hexdigest()==p[\"sha256\"],p
print(\"somas conferidas\")"
[ -f apps.json ] && cp apps.json apps.anterior.json || true; mv apps.json.novo apps.json
ls Tino-* | while read -r a; do grep -qF "\"$a\"" apps.json apps.anterior.json 2>/dev/null || rm -f -- "$a"; done; du -sh .'
