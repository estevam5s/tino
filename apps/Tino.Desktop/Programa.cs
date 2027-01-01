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

    /// <summary>TINO_PROVA=pasta: abre, mostra a entrada e uma página isolada, anota o que funcionou e fecha. Usado na montagem de cada sistema.</summary>
    static async Task Prova(string pasta)
    {
        Directory.CreateDirectory(pasta); var l = new List<string>(); void diz(string t) { l.Add(t); Console.WriteLine(t); } var cod = 0;
        try
        {
            for (var i = 0; i < 100 && App.Tela is null; i++) await Task.Delay(100); await Task.Delay(2500); diz("ok abriu"); Foto(Path.Combine(pasta, "entrada.png")); var e = App.Tela!.Estado;
            e.Plataforma.GuardaPasse("passe-de-prova"); var v = e.Plataforma.LePasse(); diz(v == "passe-de-prova" ? "ok guarda o passe" : "FALHOU guarda do passe"); if (v != "passe-de-prova") cod = 1; e.Plataforma.GuardaPasse(null); if (e.Plataforma.LePasse() is not null) { diz("FALHOU apagar o passe"); cod = 1; }
            App.Tela.Previa(new("html", "<!doctype html><title>Prova</title><body style='background:#ffb800;font:40px sans-serif'><p>Página isolada</p><script>fetch('https://example.com').then(function(){throw new Error('REDE ABERTA')},function(){setTimeout(function(){throw new Error('pagina rodou sem rede')},50)})</script>", "Prova")); string r = "";
            for (var i = 0; i < 200; i++) { await Task.Delay(100); r = Textos(App.Tela).FirstOrDefault(t => t.Contains("deu erro") || t.Contains("não tem o componente")) ?? ""; if (r.Length > 0) break; }
            diz(r.Contains("pagina rodou sem rede") ? "ok página isolada" : $"AVISO página isolada: {(r.Length > 0 ? r : "sem resposta do quadro")}"); await Task.Delay(1500); File.WriteAllText(Path.Combine(pasta, "pronta"), ""); await Task.Delay(4000);
        }
        catch (Exception x) { diz("FALHOU " + x); cod = 1; }
        File.WriteAllLines(Path.Combine(pasta, "prova.txt"), l); Environment.Exit(cod);
    }
    static IEnumerable<string> Textos(Visual v) => Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(v).OfType<TextBlock>().Select(t => t.Text ?? "");
    static void Foto(string f) { var w = TopLevel.GetTopLevel(App.Tela!)!; var b = new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize((int)w.Bounds.Width, (int)w.Bounds.Height)); b.Render(w); b.Save(f, new Avalonia.Media.Imaging.PngBitmapEncoderOptions()); }
}
