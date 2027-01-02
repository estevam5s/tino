#!/bin/bash
# Como o publicar.sh, mas o servidor baixa do GitHub sozinho: serve quando a internet daqui está lenta (são 450 MB).
# Uso: apps/publicar-direto.sh MONTAGEM [MONTAGEM...]. O pacote repetido vale o da última. O endereço do GitHub vale um minuto e vai pela entrada, não na linha de comando.
set -euo pipefail; cd "$(dirname "$0")"; [ $# -gt 0 ]; V=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' Directory.Build.props)
S="ssh -i $HOME/.ssh/nexodesk-vps -o BatchMode=yes root@77.216.203.35"; $S 'rm -rf /opt/tino/baixando; mkdir -p /opt/tino/baixando/p'
sed -n "/<<'P'/,/^P\$/p" publicar.sh | sed '1d;$d' | $S 'cat > /opt/tino/baixando/lista.py'; $S 'cat > /opt/tino/baixando/novidades.txt' < novidades.txt; n=10
for R in "$@"; do for id in $(gh api "repos/estevam5s/tino/actions/runs/$R/artifacts" --jq '.artifacts[]|select(.name|startswith("pacote-"))|.id'); do n=$((n+1))
  U=$(printf 'header = "Authorization: Bearer %s"\n' "$(gh auth token)" | curl -s -K - -o /dev/null -w '%{redirect_url}' "https://api.github.com/repos/estevam5s/tino/actions/artifacts/$id/zip")
  printf 'url = "%s"\n' "$U" | $S "curl -sS --fail -K - -o /opt/tino/baixando/$n.zip"; done; done
$S "cd /opt/tino/baixando && python3 -I - $V" <<'P'
import zipfile,glob,sys,os,shutil
for z in sorted(glob.glob("*.zip")):
    with zipfile.ZipFile(z) as f:
        for i in f.infolist():
            b=os.path.basename(i.filename)
            if b.startswith(f"Tino-{sys.argv[1]}-"):
                with f.open(i) as a,open("p/"+b,"wb") as s: shutil.copyfileobj(a,s)
P
$S "set -e; cd /opt/tino/baixando; TZ=America/Sao_Paulo python3 -I lista.py p $V novidades.txt; chmod 644 p/*; cd ../apps; if [ -f apps.json ]; then cp apps.json apps.anterior.json; fi; mv ../baixando/p/Tino-* .; mv ../baixando/p/apps.json apps.json; rm -rf ../baixando
ls Tino-* | while read -r a; do grep -qF \"\$a\" apps.json apps.anterior.json 2>/dev/null || rm -f -- \"\$a\"; done; du -sh ."
