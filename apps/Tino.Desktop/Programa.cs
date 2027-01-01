using System.IO.Pipes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Tino.Desktop;

static class Programa
{
    static string Cano => "tino-app-" + Environment.UserName;
    [STAThread]
    public static int Main(string[] args)
    {
        // aberto duas vezes, o segundo só chama o primeiro para a frente
        if (Environment.GetEnvironmentVariable("TINO_PROVA") is null && Chama()) return 0;
        App.Plataforma = new Computador(); var prova = Environment.GetEnvironmentVariable("TINO_PROVA"); if (prova is not null) App.Pasta = Path.Combine(Path.GetTempPath(), "tino-prova"); else _ = Atende();
        return BuildAvaloniaApp().AfterSetup(_ => { if (prova is not null) Dispatcher.UIThread.Post(() => { var t = Prova(prova); }, DispatcherPriority.Background); }).StartWithClassicDesktopLifetime(args);
    }
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect().With(new FontManagerOptions { DefaultFamilyName = "avares://Tino.Nucleo/Assets/Fontes#Instrument Sans" }).With(new MacOSPlatformOptions { ShowInDock = true }).LogToTrace();
    static bool Chama() { try { using var c = new NamedPipeClientStream(".", Cano, PipeDirection.Out, PipeOptions.CurrentUserOnly); c.Connect(250); c.WriteByte(1); return true; } catch (Exception) { return false; } }
    static async Task Atende() { while (true) try { using var s = new NamedPipeServerStream(Cano, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly); await s.WaitForConnectionAsync(); if (s.ReadByte() == 1) Dispatcher.UIThread.Post(() => App.Mostra?.Invoke()); } catch (Exception) { await Task.Delay(2000); } }

    /// <summary>TINO_PROVA=pasta: abre, confere o passe e a página isolada, anota o que funcionou e fecha. Usado na montagem de cada sistema.</summary>
    static async Task Prova(string pasta)
    {
        Directory.CreateDirectory(pasta); var l = new List<string>();
        var bom = await Autoteste.Roda(t => { l.Add(t); Console.WriteLine(t); }, () => Foto(Path.Combine(pasta, "entrada.png"))); await Task.Delay(1500); File.WriteAllText(Path.Combine(pasta, "pronta"), ""); await Task.Delay(4000);
        File.WriteAllLines(Path.Combine(pasta, "prova.txt"), l); Environment.Exit(bom ? 0 : 1);
    }
    static void Foto(string f) { var w = TopLevel.GetTopLevel(App.Tela!)!; var b = new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize((int)w.Bounds.Width, (int)w.Bounds.Height)); b.Render(w); b.Save(f, new Avalonia.Media.Imaging.PngBitmapEncoderOptions()); }
}
