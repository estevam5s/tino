using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Security.Keystore;
using Android.Speech.Tts;
using Avalonia;
using Avalonia.Android;
using Avalonia.Media;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;

namespace Tino.Celular;

[Application]
public class Programa(nint h, JniHandleOwnership t) : AvaloniaAndroidApplication<App>(h, t)
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder b) { App.Plataforma = new Telefone(this); var c = base.CustomizeAppBuilder(b).With(new FontManagerOptions { DefaultFamilyName = "avares://Tino.Nucleo/Assets/Fontes#Instrument Sans" });
#if PROVA
        c = c.AfterSetup(_ => Avalonia.Threading.Dispatcher.UIThread.Post(() => { var t = Autoteste.Roda(x => Console.WriteLine("TINO " + x)); }, Avalonia.Threading.DispatcherPriority.Background));
#endif
        return c; }
}

[Activity(Label = "Tino", Theme = "@style/Tino", Icon = "@mipmap/icone", MainLauncher = true, Exported = true, LaunchMode = LaunchMode.SingleTask, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode | ConfigChanges.Density | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden)]
public class Tela : AvaloniaMainActivity { }

/// <summary>O passe fica cifrado com uma chave que nasce no Keystore e não sai do aparelho.</summary>
public sealed class Telefone(Context c) : Java.Lang.Object, IPlataforma, TextToSpeech.IOnInitListener
{
    const string Chave = "tino-passe"; ISharedPreferences P => c.GetSharedPreferences("tino", FileCreationMode.Private)!; TextToSpeech? _voz; string? _pend; System.Action? _fim; bool _pronta;
    public bool Celular => true;
    public string Alvo => "android";
    public string Aparelho => $"{Build.Manufacturer} {Build.Model} (Android {Build.VERSION.Release})";
    static IKey Cofre() { var k = KeyStore.GetInstance("AndroidKeyStore")!; k.Load(null); if (k.GetKey(Chave, null) is { } j) return j; var g = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, "AndroidKeyStore")!; g.Init(new KeyGenParameterSpec.Builder(Chave, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt).SetBlockModes(KeyProperties.BlockModeGcm)!.SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone)!.SetKeySize(256)!.Build()); return g.GenerateKey()!; }
    public string? LePasse() { try { if (P.GetString("p", null) is not { } t) return null; var b = Convert.FromBase64String(t); var x = Cipher.GetInstance("AES/GCM/NoPadding")!; x.Init(CipherMode.DecryptMode, Cofre(), new GCMParameterSpec(128, b, 0, 12)); return System.Text.Encoding.UTF8.GetString(x.DoFinal(b, 12, b.Length - 12)!); } catch (System.Exception) { return null; } }
    public void GuardaPasse(string? p) { var e = P.Edit()!; if (p is null) e.Remove("p"); else { var x = Cipher.GetInstance("AES/GCM/NoPadding")!; x.Init(CipherMode.EncryptMode, Cofre()); e.PutString("p", Convert.ToBase64String([.. x.GetIV()!, .. x.DoFinal(System.Text.Encoding.UTF8.GetBytes(p))!])); } e.Commit(); }
    public void Fala(string t, System.Action fim) { _fim = fim; _pend = t; if (_voz is null) _voz = new(c, this); else if (_pronta) Diz(); }
    public void OnInit(OperationResult r) { _pronta = r == OperationResult.Success; if (!_pronta) { _voz = null; App.Tela?.Estado.Avisar("Este aparelho não tem uma voz instalada."); _fim?.Invoke(); return; } _voz!.SetLanguage(Java.Util.Locale.ForLanguageTag("pt-BR")); _voz.SetOnUtteranceProgressListener(new Ouve(() => _fim?.Invoke())); Diz(); }
    void Diz() { if (_pend is not { } t) return; _pend = null; var n = TextToSpeech.MaxSpeechInputLength - 100; for (var i = 0; i < t.Length; i += n) _voz!.Speak(t.Substring(i, Math.Min(n, t.Length - i)), i == 0 ? QueueMode.Flush : QueueMode.Add, null, i + n >= t.Length ? "fim" : "meio"); }
    public void Cala() { _pend = null; _voz?.Stop(); }
    public void Avisa(string a, string b) { }
    sealed class Ouve(System.Action fim) : UtteranceProgressListener { public override void OnStart(string? i) { } public override void OnDone(string? i) { if (i == "fim") fim(); } [Obsolete] public override void OnError(string? i) => fim(); }
}
