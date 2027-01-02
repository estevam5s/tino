using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Tino.Desktop;

/// <summary>Windows, macOS e Linux: cofre do sistema, voz e avisos.</summary>
public sealed class Computador : IPlataforma
{
    const string Servico = "Tino", Conta = "passe"; static string Arq => Path.Combine(Ajustes.Abre(App.Pasta).Pasta, "passe"); Process? _voz;
    static string Arco => RuntimeInformation.OSArchitecture == Architecture.Arm64 ? "arm64" : "x64";
    static readonly bool Prova = Environment.GetEnvironmentVariable("TINO_PROVA") is not null;
    public bool Celular => false;
    public string Aparelho => $"{Environment.MachineName.Split('.')[0]} ({(OperatingSystem.IsWindows() ? "Windows" : OperatingSystem.IsMacOS() ? "macOS" : "Linux")})";
    public string Alvo => OperatingSystem.IsWindows() ? $"windows-{Arco}" : OperatingSystem.IsMacOS() ? $"macos-{Arco}" : $"linux-{Arco}{(Environment.GetEnvironmentVariable("APPIMAGE") is null ? "-deb" : "")}";

    // ---------- passe ----------
    public string? LePasse()
    {
        try
        {
            if (OperatingSystem.IsWindows()) return File.Exists(Arq) ? Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Arq), null, DataProtectionScope.CurrentUser)) : null;
            if (OperatingSystem.IsMacOS() && !Prova && Chaves.Le(Servico, Conta) is { } m) return m;
            if (OperatingSystem.IsLinux() && Roda("secret-tool", null, "lookup", "service", Servico, "account", Conta) is { Length: > 0 } s) return s.Trim();
            return File.Exists(Arq) ? File.ReadAllText(Arq) : null;
        }
        catch (Exception) { return null; }
    }
    public void GuardaPasse(string? p)
    {
        try { File.Delete(Arq); } catch (IOException) { }
        if (OperatingSystem.IsWindows()) { if (p is not null) File.WriteAllBytes(Arq, ProtectedData.Protect(Encoding.UTF8.GetBytes(p), null, DataProtectionScope.CurrentUser)); return; }
        if (OperatingSystem.IsMacOS() && !Prova) { if (p is null) { Chaves.Apaga(Servico, Conta); return; } if (Chaves.Poe(Servico, Conta, p)) return; }
        if (OperatingSystem.IsLinux()) { if (p is null) { Roda("secret-tool", null, "clear", "service", Servico, "account", Conta); return; } if (Roda("secret-tool", p, "store", "--label=Tino", "service", Servico, "account", Conta) is not null) return; }
        if (p is null) return;
        // sem cofre no sistema, fica num arquivo que só a própria pessoa lê
        using var f = new FileStream(Arq, new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write, UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite }); f.Write(Encoding.UTF8.GetBytes(p));
    }
    static Process? Abre(string prog, string? entra, params string[] a)
    {
        try { var i = new ProcessStartInfo(prog) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardInputEncoding = new UTF8Encoding(false) }; foreach (var x in a) i.ArgumentList.Add(x); var p = Process.Start(i); if (p is null) return null; p.BeginErrorReadLine(); if (entra is not null) p.StandardInput.Write(entra); p.StandardInput.Close(); return p; } catch (Exception) { return null; }
    }
    static string? Roda(string prog, string? entra, params string[] a) { using var p = Abre(prog, entra, a); if (p is null) return null; var t = p.StandardOutput.ReadToEndAsync(); if (!p.WaitForExit(4000)) { p.Kill(true); return null; } return p.ExitCode == 0 ? t.Result : null; }

    // ---------- voz e avisos ----------
    public void Fala(string t, Action fim)
    {
        Cala(); var p = OperatingSystem.IsMacOS() ? Abre("/usr/bin/say", t, Voz() is { } v ? ["-v", v, "-f", "-"] : ["-f", "-"]) : OperatingSystem.IsWindows() ? Abre("powershell", t, "-NoProfile", "-Command", "[Console]::InputEncoding=[Text.Encoding]::UTF8; Add-Type -AssemblyName System.Speech; $s=New-Object System.Speech.Synthesis.SpeechSynthesizer; $v=$s.GetInstalledVoices()|?{$_.VoiceInfo.Culture.Name -eq 'pt-BR'}|select -First 1; if($v){$s.SelectVoice($v.VoiceInfo.Name)}; $s.Speak([Console]::In.ReadToEnd())") : Abre("espeak-ng", t, "-v", "pt-br", "--stdin") ?? Abre("spd-say", t, "-l", "pt-BR", "-w", "-e");
        if (p is null) { App.Tela?.Estado.Avisar("Este computador não tem uma voz instalada."); fim(); return; } _voz = p; p.StandardOutput.ReadToEndAsync(); p.EnableRaisingEvents = true; p.Exited += (_, _) => { if (_voz == p) _voz = null; fim(); };
    }
    static string? _v; static string? Voz() => _v ??= Roda("/usr/bin/say", null, "-v", "?")?.Split('\n').FirstOrDefault(l => l.Contains("pt_BR"))?.Split("  ")[0].Trim();
    public void Cala() { var p = _voz; _voz = null; try { p?.Kill(true); } catch (Exception) { } }
    public void Avisa(string titulo, string texto)
    {
        if (OperatingSystem.IsMacOS()) Abre("/usr/bin/osascript", null, "-e", "on run a", "-e", "display notification (item 2 of a) with title (item 1 of a)", "-e", "end run", titulo, texto);
        else if (OperatingSystem.IsWindows()) Abre("powershell", texto, "-NoProfile", "-Command", "[Console]::InputEncoding=[Text.Encoding]::UTF8; Add-Type -AssemblyName System.Windows.Forms,System.Drawing; $n=New-Object System.Windows.Forms.NotifyIcon; $n.Icon=[System.Drawing.SystemIcons]::Information; $n.Visible=$true; $n.ShowBalloonTip(6000,'Tino',[Console]::In.ReadToEnd(),'None'); Start-Sleep 7; $n.Dispose()");
        else Abre("notify-send", null, "-a", "Tino", "-i", "tino", "--", titulo, texto);
    }
}

/// <summary>Chaves do macOS, direto pela biblioteca do sistema: o passe nunca passa por linha de comando.</summary>
static partial class Chaves
{
    const string S = "/System/Library/Frameworks/Security.framework/Security", CF = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
    [LibraryImport(S)] private static partial int SecKeychainAddGenericPassword(nint k, int sl, byte[] s, int cl, byte[] c, int pl, byte[] p, nint item);
    [LibraryImport(S)] private static partial int SecKeychainFindGenericPassword(nint k, int sl, byte[] s, int cl, byte[] c, out int pl, out nint p, out nint item);
    [LibraryImport(S)] private static partial int SecKeychainItemDelete(nint item);
    [LibraryImport(S)] private static partial int SecKeychainItemFreeContent(nint a, nint p);
    [LibraryImport(CF)] private static partial void CFRelease(nint o);
    static byte[] B(string t) => Encoding.UTF8.GetBytes(t);
    public static string? Le(string s, string c) { if (SecKeychainFindGenericPassword(0, B(s).Length, B(s), B(c).Length, B(c), out var n, out var p, out var i) != 0) return null; var t = Marshal.PtrToStringUTF8(p, n); SecKeychainItemFreeContent(0, p); if (i != 0) CFRelease(i); return t; }
    public static void Apaga(string s, string c) { if (SecKeychainFindGenericPassword(0, B(s).Length, B(s), B(c).Length, B(c), out _, out var p, out var i) != 0) return; SecKeychainItemFreeContent(0, p); SecKeychainItemDelete(i); CFRelease(i); }
    public static bool Poe(string s, string c, string v) { Apaga(s, c); return SecKeychainAddGenericPassword(0, B(s).Length, B(s), B(c).Length, B(c), B(v).Length, B(v), 0) == 0; }
}
