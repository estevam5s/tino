#!/bin/bash
# No emulador: o pacote de verdade abre no claro e no escuro; a montagem de prova confere o cofre e a página isolada.
set -eu; mkdir -p prova; P=br.com.estevamsouza.tino; adb shell settings put global hide_error_dialogs 1
abre() { adb logcat -c; adb shell monkey -p $P -c android.intent.category.LAUNCHER 1 >/dev/null; }
vivo() { adb shell pidof $P >/dev/null || { adb logcat -d | grep -iE "AndroidRuntime|DOTNET|mono|tino" | tail -60; exit 1; }; }
adb install -r saida/*.apk; abre; sleep 30; vivo; adb exec-out screencap -p > prova/android.png; adb shell cmd uimode night yes; sleep 4; vivo; adb exec-out screencap -p > prova/android-escuro.png
adb install -r prova.apk; abre; for i in $(seq 40); do sleep 2; adb logcat -d | grep -q "TINO fim" && break; done; sleep 2; adb exec-out screencap -p > prova/android-pagina.png
adb logcat -d | grep -o "TINO .*" | tee prova/prova.txt; if grep -q FALHOU prova/prova.txt || ! grep -q "isolada" prova/prova.txt; then adb logcat -d | tail -80; exit 1; fi
