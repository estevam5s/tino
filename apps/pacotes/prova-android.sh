#!/bin/bash
# Instala no emulador, abre, toca em Entrar e fotografa. Falha se o aplicativo cair.
set -eu; mkdir -p prova; P=br.com.estevamsouza.tino; adb install -r saida/*.apk; adb logcat -c; adb shell monkey -p $P -c android.intent.category.LAUNCHER 1 >/dev/null; sleep 30; adb exec-out screencap -p > prova/android.png
adb shell pidof $P || { adb logcat -d | grep -iE "AndroidRuntime|mono|DOTNET|tino" | tail -60; exit 1; }
adb shell cmd uimode night yes; sleep 4; adb exec-out screencap -p > prova/android-escuro.png; adb shell pidof $P; adb logcat -d | grep -iE "FATAL|Unhandled" | head || true
