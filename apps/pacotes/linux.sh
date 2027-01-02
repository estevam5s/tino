#!/bin/bash
# Monta o AppImage e o .deb. Uso: pacotes/linux.sh x64|arm64 VERSAO, na própria arquitetura.
set -euo pipefail; cd "$(dirname "$0")/.."; A=$1 V=$2; T=$(mktemp -d); D=$([ "$A" = x64 ] && echo amd64 || echo arm64); U=$([ "$A" = x64 ] && echo x86_64 || echo aarch64); mkdir -p saida
dotnet publish Tino.Desktop -c Release -r "linux-$A" -p:Version="$V" -o "$T/app" -v q --nologo; chmod 755 "$T/app/Tino"
desk() { printf '[Desktop Entry]\nType=Application\nName=Tino\nComment=Converse com o Tino\nExec=%s\nIcon=tino\nCategories=Utility;Office;\nStartupWMClass=Tino\nTerminal=false\n' "$1"; }
R="$T/deb"; mkdir -p "$R/DEBIAN" "$R/opt/tino" "$R/usr/bin" "$R/usr/share/applications" "$R/usr/share/icons/hicolor/512x512/apps"; cp -R "$T/app/." "$R/opt/tino/"; ln -s /opt/tino/Tino "$R/usr/bin/tino-app"; desk tino-app > "$R/usr/share/applications/tino.desktop"; cp Tino/Assets/icone.png "$R/usr/share/icons/hicolor/512x512/apps/tino.png"
cat > "$R/DEBIAN/control" <<X
Package: tino-app
Version: $V
Architecture: $D
Maintainer: Estevam Souza <contato@estevamsouza.com.br>
Installed-Size: $(du -sk "$R/opt" | cut -f1)
Depends: libc6, libx11-6, libice6, libsm6, libfontconfig1, libssl3t64 | libssl3, libicu78 | libicu77 | libicu76 | libicu74 | libicu72 | libicu70, ca-certificates
Recommends: libwebkit2gtk-4.1-0, libsecret-tools, libnotify-bin, espeak-ng
Section: utils
Priority: optional
Homepage: https://tino.77-216-203-35.sslip.io
Description: Aplicativo do Tino
 Conversa com modelos do seu servidor ou da nuvem, com projetos, arquivos e tarefas.
X
dpkg-deb --root-owner-group -Zxz --build "$R" "saida/Tino-$V-linux-$A.deb" >/dev/null
I="$T/Tino.AppDir"; mkdir -p "$I/usr/bin"; cp -R "$T/app/." "$I/usr/bin/"; desk Tino > "$I/tino.desktop"; cp Tino/Assets/icone.png "$I/tino.png"; ln -s tino.png "$I/.DirIcon"; printf '#!/bin/sh\n# sem a biblioteca de idiomas do sistema, abre mesmo assim\nldconfig -p 2>/dev/null | grep -q libicuuc || ls /usr/lib*/libicuuc* /usr/lib/*/libicuuc* >/dev/null 2>&1 || export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1\nexec "$(dirname "$(readlink -f "$0")")/usr/bin/Tino" "$@"\n' > "$I/AppRun"; chmod 755 "$I/AppRun"
curl -fsSL -o "$T/ait" "https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-$U.AppImage"; chmod 755 "$T/ait"; ARCH=$U "$T/ait" --appimage-extract-and-run "$I" "saida/Tino-$V-linux-$A.AppImage" >/dev/null; rm -rf "$T"; ls -la saida
