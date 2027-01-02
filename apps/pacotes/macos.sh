#!/bin/bash
# Monta Tino.app e o .dmg. Uso: pacotes/macos.sh arm64|x64 VERSAO. Sem conta paga da Apple, a assinatura é local (ad hoc).
set -euo pipefail; cd "$(dirname "$0")/.."; A=$1 V=$2; T=$(mktemp -d); P="$T/dmg/Tino.app/Contents"; mkdir -p "$P/MacOS" "$P/Resources" saida
dotnet publish Tino.Desktop -c Release -r "osx-$A" -p:Version="$V" -o "$P/MacOS" -v q --nologo
I="$T/i.iconset"; mkdir "$I"; for n in 16 32 128 256 512; do sips -z $n $n pacotes/macos.png --out "$I/icon_${n}x$n.png" >/dev/null; sips -z $((n*2)) $((n*2)) pacotes/macos.png --out "$I/icon_${n}x$n@2x.png" >/dev/null; done; iconutil -c icns "$I" -o "$P/Resources/tino.icns"
cat > "$P/Info.plist" <<X
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict><key>CFBundleName</key><string>Tino</string><key>CFBundleDisplayName</key><string>Tino</string><key>CFBundleIdentifier</key><string>br.com.estevamsouza.tino</string><key>CFBundleVersion</key><string>$V</string><key>CFBundleShortVersionString</key><string>$V</string><key>CFBundlePackageType</key><string>APPL</string><key>CFBundleExecutable</key><string>Tino</string><key>CFBundleIconFile</key><string>tino</string><key>CFBundleDevelopmentRegion</key><string>pt-BR</string><key>LSMinimumSystemVersion</key><string>12.0</string><key>NSHighResolutionCapable</key><true/><key>LSApplicationCategoryType</key><string>public.app-category.productivity</string></dict></plist>
X
cat > "$T/e.plist" <<X
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict><key>com.apple.security.cs.allow-jit</key><true/><key>com.apple.security.cs.allow-unsigned-executable-memory</key><true/><key>com.apple.security.cs.disable-library-validation</key><true/></dict></plist>
X
xattr -cr "$T/dmg"; find "$P/MacOS" -name '*.dylib' -exec codesign --force -s - {} \; 2>/dev/null; codesign --force --deep -s - --entitlements "$T/e.plist" "$T/dmg/Tino.app"; codesign --verify --deep "$T/dmg/Tino.app"
ln -s /Applications "$T/dmg/Applications"; rm -f "saida/Tino-$V-macos-$A.dmg"
for i in 1 2 3 4; do hdiutil create -quiet -volname Tino -srcfolder "$T/dmg" -format ULFO "saida/Tino-$V-macos-$A.dmg" && break; sleep 5; done; rm -rf "${PROVA:-$T/nada}"; [ -n "${PROVA:-}" ] && cp -R "$T/dmg/Tino.app" "$PROVA"; rm -rf "$T"; ls -la saida
