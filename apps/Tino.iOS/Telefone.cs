using AVFoundation;
using Avalonia;
using Avalonia.iOS;
using Avalonia.Media;
using Foundation;
using Security;
using UIKit;

namespace Tino.Celular;

public class Programa { static void Main(string[] a) => UIApplication.Main(a, null, typeof(Entrada)); }

[Register("Entrada")]
public class Entrada : AvaloniaAppDelegate<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder b) { App.Plataforma = new Telefone(); var c = base.CustomizeAppBuilder(b).With(new FontManagerOptions { DefaultFamilyName = "avares://Tino.Nucleo/Assets/Fontes#Instrument Sans" });
#if PROVA
        c = c.AfterSetup(_ => Avalonia.Threading.Dispatcher.UIThread.Post(() => { var t = Autoteste.Roda(x => Console.WriteLine("TINO " + x)); }, Avalonia.Threading.DispatcherPriority.Background));
#endif
        return c; }
}

/// <summary>O passe fica nas Chaves do iPhone, só neste aparelho e só com ele desbloqueado.</summary>
public sealed class Telefone : IPlataforma
{
    AVSpeechSynthesizer? _voz; Action? _fim; static SecRecord Qual => new(SecKind.GenericPassword) { Service = "br.com.estevamsouza.tino", Account = "passe" };
    public bool Celular => true;
    public string Alvo => "ios";
    public string Aparelho => $"{UIDevice.CurrentDevice.Model} (iOS {UIDevice.CurrentDevice.SystemVersion})";
    public string? LePasse() => SecKeyChain.QueryAsData(Qual) is { } d ? NSString.FromData(d, NSStringEncoding.UTF8)?.ToString() : null;
    public void GuardaPasse(string? p) { SecKeyChain.Remove(Qual); if (p is null) return; var r = Qual; r.ValueData = NSData.FromString(p); r.Accessible = SecAccessible.WhenUnlockedThisDeviceOnly; SecKeyChain.Add(r); }
    public void Fala(string t, Action fim) { _fim = fim; if (_voz is null) { _voz = new(); _voz.DidFinishSpeechUtterance += (_, _) => _fim?.Invoke(); } AVAudioSession.SharedInstance().SetCategory(AVAudioSessionCategory.Playback); _voz.SpeakUtterance(new AVSpeechUtterance(t) { Voice = AVSpeechSynthesisVoice.FromLanguage("pt-BR") }); }
    public void Cala() => _voz?.StopSpeaking(AVSpeechBoundary.Immediate);
    public void Avisa(string a, string b) { }
}
