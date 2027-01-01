// Provas do aplicativo sem abrir janela: liga num Tino de verdade (endereço em BASE), usa como uma pessoa usaria e fotografa.
// BASE=http://localhost:3040 FOTOS=/pasta dotnet run --project apps/Tino.Provas [passo...]
using System.Diagnostics;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Tino;

var b = Environment.GetEnvironmentVariable("BASE") ?? "http://localhost:3040"; var fotos = Environment.GetEnvironmentVariable("FOTOS") ?? Path.Combine(Path.GetTempPath(), "tino-provas"); Directory.CreateDirectory(fotos); var pasta = Path.Combine(Path.GetTempPath(), "tino-prova-" + Environment.ProcessId);
var plat = new Plat(); App.Plataforma = plat; App.Servidor = b; App.Pasta = pasta; var ruins = 0; var so = args.ToHashSet();
AppDomain.CurrentDomain.UnhandledException += (_, x) => Console.WriteLine("QUEBROU " + x.ExceptionObject); TaskScheduler.UnobservedTaskException += (_, x) => { Console.WriteLine("SOLTO " + x.Exception.InnerException); ruins++; };
using var s = HeadlessUnitTestSession.StartNew(typeof(Prova));
await s.Dispatch(async () =>
{
    Window w = null!; Casca c = null!; Estado e = null!; var avisos = new List<string>();
    void nova(double l, double a, bool cel = false) { w?.Close(); plat.Celular = cel; c = App.Monta(); e = c.Estado; e.Aviso += avisos.Add; w = new Window { Width = l, Height = a, Content = c, WindowDecorations = WindowDecorations.None }; w.Show(); }
    IEnumerable<T> todos<T>() where T : Control => w.GetVisualDescendants().OfType<T>().Where(x => x.IsEffectivelyVisible);
    Control? acha(string n) => w.GetVisualDescendants().Concat(todos<Control>().SelectMany(_ => Array.Empty<Visual>())).OfType<Control>().Concat(OverlayDe(w)).FirstOrDefault(x => x.IsEffectivelyVisible && AutomationProperties.GetName(x) == n);
    async Task<bool> ate(Func<bool> f, int ms = 15000) { var t = Stopwatch.StartNew(); while (t.ElapsedMilliseconds < ms) { Dispatcher.UIThread.RunJobs(); if (f()) return true; await Task.Delay(40); } return false; }
    async Task toca(string n) { if (!await ate(() => acha(n) is not null, 6000)) throw new Exception("não achei " + n); var x = acha(n)!; x.BringIntoView(); Dispatcher.UIThread.RunJobs(); var r = TopLevel.GetTopLevel(x)!; var p = x.TranslatePoint(new(x.Bounds.Width / 2, x.Bounds.Height / 2), r)!.Value; r.MouseMove(p); r.MouseDown(p, MouseButton.Left); r.MouseUp(p, MouseButton.Left); Dispatcher.UIThread.RunJobs(); await Task.Delay(120); Dispatcher.UIThread.RunJobs(); }
    bool tem(string t) => todos<TextBlock>().Any(x => (x.Text ?? "").Contains(t) || (x.Inlines?.Text ?? "").Contains(t));
    async Task foto(string n) { await Task.Delay(350); Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); w.CaptureRenderedFrame()?.Save(Path.Combine(fotos, n + ".png"), new Avalonia.Media.Imaging.PngBitmapEncoderOptions());
        // nada pode passar da largura da janela
        foreach (var x in todos<Button>()) if (x.TranslatePoint(new(x.Bounds.Width, 0), w) is { } q && q.X > w.Width + 1 && x.FindAncestorOfType<ScrollViewer>() is var sv && (sv is null || sv.HorizontalScrollBarVisibility == Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled)) { Console.WriteLine($"  passa da tela em {n}: {AutomationProperties.GetName(x)} {q.X:0}"); ruins++; } }
    async Task passo(string n, Func<Task> f) { if (so.Count > 0 && !so.Contains(n.Split(' ')[0])) return; var k = avisos.Count; try { await f(); Console.WriteLine("ok " + n + (avisos.Count > k ? "   avisos: " + string.Join(" | ", avisos.Skip(k)) : "")); } catch (Exception x) { ruins++; Console.WriteLine($"FALHOU {n}: {x.Message}\n{x.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("Prova.cs"))}"); try { await foto("falha-" + n.Split(' ')[0]); } catch { } } }
    void exige(bool v, string t) { if (!v) throw new Exception(t); }
    async Task escreve(string t) { await ate(() => todos<TextBox>().Any(y => AutomationProperties.GetName(y) == "Mensagem"), 4000); var x = todos<TextBox>().First(y => AutomationProperties.GetName(y) == "Mensagem"); x.Focus(); x.Text = ""; w.KeyTextInput(t); Dispatcher.UIThread.RunJobs(); await Task.Delay(30); }
    Conversa? conv() => w.GetVisualDescendants().OfType<Conversa>().FirstOrDefault();

    Console.WriteLine("base " + b); nova(1280, 820); var pas = Environment.GetEnvironmentVariable("PASSE");
    if (pas is null)
    {
        await foto("entrar"); await toca("Entrar pelo navegador"); exige(await ate(() => todos<SelectableTextBlock>().Any(x => x.LetterSpacing == 3)), "sem código"); var cod = todos<SelectableTextBlock>().First(x => x.LetterSpacing == 3).Text!; await foto("codigo"); Console.WriteLine("CODIGO " + cod);
        exige(await ate(() => e.Motor.Passe is not null, 90000), "ninguém liberou"); Console.WriteLine("ok entrar pelo navegador"); File.WriteAllText(Path.Combine(fotos, "passe"), e.Motor.Passe!);
    }
    else { plat.P = pas; nova(1280, 820); }
    exige(await ate(() => e.Modelos.Count > 0 && e.Nome.Length > 0 && e.Sessoes is not null, 40000), $"não leu a conta: modelos {e.Modelos.Count}, nome '{e.Nome}', avisos {string.Join(" | ", avisos)}");
    await passo("novo", async () => { await foto("novo"); await toca("Slides"); await foto("slides"); await toca("Tino 3D"); await foto("3d"); });
    await passo("conversa responde e desenha", async () => { c.Novo(); await escreve("pense: quando a tainha chega?"); exige(acha("Enviar")?.IsEnabled == true, "enviar apagado"); await toca("Enviar"); exige(await ate(() => conv() is not null, 20000), "não abriu a conversa"); await ate(() => tem("Pens"), 8000); await foto("vivo"); exige(await ate(() => tem("Mais em") && acha("Responder de novo") is not null, 40000), "não terminou"); await foto("conversa"); exige(tem("Pensou"), "sem pensamento"); await toca("Editar"); await foto("edita"); await toca("Cancelar"); await toca("Favoritar"); exige(await ate(() => e.Sessoes!.Any(x => x.Estrela)), "não favoritou"); });
    await passo("previa abre a página criada", async () => { c.Novo(); await escreve("crie uma página da maré"); await toca("Enviar"); exige(await ate(() => w.GetVisualDescendants().OfType<PainelPrevia>().Any(), 40000), "não abriu ao lado"); await foto("previa"); await toca("Código"); await foto("previa-codigo"); await toca("Ocupar a tela"); await foto("previa-cheia"); await toca("Fechar"); exige(!w.GetVisualDescendants().OfType<PainelPrevia>().Any(), "não fechou"); });
    await passo("agente cria arquivo", async () => { c.Novo(); await ate(() => w.GetVisualDescendants().OfType<Compositor>().Any()); w.GetVisualDescendants().OfType<Compositor>().First().PoeModo("agente"); await foto("modo-agente"); await escreve("crie um arquivo com o resumo"); await toca("Enviar"); exige(await ate(() => acha("resumo.csv") is not null, 50000), "sem o arquivo"); await foto("agente"); await toca("resumo.csv"); exige(await ate(() => w.GetVisualDescendants().OfType<PainelPrevia>().Any()), "não abriu o arquivo"); await foto("csv"); await toca("Fechar"); });
    await passo("parar interrompe", async () => { c.Novo(); await escreve("responda devagar"); await toca("Enviar"); exige(await ate(() => conv() is not null && acha("Parar a resposta") is not null, 20000), "sem parar"); await Task.Delay(1500); await toca("Parar a resposta"); exige(await ate(() => acha("Enviar") is not null, 15000), "não parou"); await foto("parou"); });
    await passo("barra lista os pedidos", async () => { c.Novo(); await escreve("/"); await ate(() => false, 400); await foto("barra"); exige(e.Pedidos.Length > 3, "sem pedidos"); w.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, null); await ate(() => false, 300); await foto("barra-usou"); });
    foreach (var (r, n) in new[] { ("conversas", "Conversas"), ("projetos", "Projetos"), ("biblioteca", "Biblioteca"), ("tarefas", "Central de tarefas"), ("modelos", "Modelos e chaves"), ("plugins", "Plugins"), ("meu", "Meu Tino"), ("inspiracao", "Inspiração"), ("ajustes", "Ajustes") }) await passo("pagina-" + r, async () => { c.Vai(r); exige(await ate(() => tem(n)), "sem título"); await ate(() => false, 1500); await foto("p-" + r); });
    await passo("projeto nasce e guarda instruções", async () => { var nome = "Safra " + DateTime.Now.ToString("HHmmss"); c.Vai("projetos"); await ate(() => false, 500); await toca("Projeto"); ((TextBox)acha("Nome")!).Text = nome; ((TextBox)acha("Instruções")!).Text = "Responda como pescador."; await foto("projeto-novo"); await toca("Criar projeto"); exige(await ate(() => c.Rota.StartsWith("projetos/safra")), "não abriu"); exige(await ate(() => acha("Instruções do projeto") is TextBox { IsEnabled: true } t && t.Text == "Responda como pescador."), "instrução não voltou"); await foto("projeto"); await escreve("resposta curta"); await toca("Enviar"); exige(await ate(() => tem("Certo."), 30000), "não respondeu"); });
    await passo("tarefa agenda, para e apaga", async () => { c.Vai("tarefas"); await ate(() => false, 800); await toca("Nova tarefa"); ((TextBox)acha("O que fazer")!).Text = "Resuma as notícias da pesca"; await foto("tarefa-nova"); await toca("Agendar"); exige(await ate(() => tem("todo dia às 08:00"), 15000), "não agendou: " + avisos.LastOrDefault()); await foto("tarefa"); await toca("Parar"); exige(await ate(() => tem("parada")), "não parou"); await toca("Retomar"); exige(await ate(() => tem("próxima")), "não retomou"); });
    await passo("meu guarda o jeito", async () => { c.Vai("meu"); exige(await ate(() => acha("Instruções para o Tino") is TextBox { IsEnabled: true }), "não leu"); await toca("Direto"); await toca("Guardar"); exige(await ate(() => avisos.Any(x => x.StartsWith("Guardado"))), "não guardou"); });
    await passo("modelo baixa com andamento", async () => { c.Vai("modelos"); await ate(() => acha("Conversar") is not null); await toca("Conversar"); exige(e.Ajustes.Modelo == "ollama/qwen3.5:2b" || e.Ajustes.Modelo.StartsWith("ollama/"), e.Ajustes.Modelo); e.Ajustes.Modelo = Estado.Padrao; });
    await passo("procura e atalhos", async () => { c.Novo(); c.Focus(); w.KeyPress(Key.K, RawInputModifiers.Control, PhysicalKey.K, null); exige(await ate(() => todos<TextBox>().Any(x => AutomationProperties.GetName(x) == "Procurar")), "não abriu"); w.KeyTextInput("bibl"); await ate(() => false, 300); await foto("procura"); w.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, null); exige(await ate(() => c.Rota == "biblioteca"), "não foi: " + c.Rota); exige(c.Recua() && c.Rota == "novo", "não voltou"); });
    await passo("escuro", async () => { App.Tema("escuro"); c.Novo(); await foto("escuro-novo"); var x = e.Sessoes!.FirstOrDefault(z => z.Titulo.Contains("tainha")); if (x is not null) { c.AbreSessao(x); await ate(() => tem("Mais em")); await foto("escuro-conversa"); } c.Vai("modelos"); await ate(() => false, 1200); await foto("escuro-modelos"); App.Tema("claro"); });
    await passo("celular", async () =>
    {
        nova(375, 780, true); exige(await ate(() => e.Modelos.Count > 0), "não leu"); await foto("cel-novo"); await toca("Abrir o menu"); await foto("cel-menu"); exige(c.Recua(), "não fechou o menu"); var x = e.Sessoes!.First(z => z.Titulo.Contains("tainha")); c.AbreSessao(x); exige(await ate(() => tem("Mais em")), "não abriu"); await foto("cel-conversa");
        foreach (var r in new[] { "conversas", "projetos", "biblioteca", "tarefas", "modelos", "plugins", "meu", "inspiracao", "slides", "ajustes" }) { c.Vai(r); await ate(() => false, 900); await foto("cel-" + r); }
        c.Novo(); await escreve("crie uma página da maré"); await toca("Enviar"); exige(await ate(() => acha("Abrir") is not null, 40000), "sem Abrir"); await toca("Abrir"); await foto("cel-previa"); exige(c.Recua() && !w.GetVisualDescendants().OfType<PainelPrevia>().Any(), "voltar não fechou");
    });
    await passo("sem-internet lê o que ficou guardado", async () => { var g = e.Guardado.Le("sessoes"); exige(g is JsonArray { Count: > 0 }, "nada guardado"); App.Servidor = "http://127.0.0.1:9"; nova(1280, 820); var x = e.Sessoes; exige(x is { Count: > 0 }, "lista vazia"); c.AbreSessao(x!.First(z => z.Titulo.Contains("tainha"))); exige(await ate(() => tem("Mais em"), 5000), "conversa não abriu"); await ate(() => false, 3000); await foto("sem-internet"); App.Servidor = b; });
    await passo("sair desliga o passe", async () => { nova(1280, 820); var p = e.Motor.Passe; exige(await ate(() => e.Modelos.Count > 0), "não leu"); await e.Sai(); exige(await ate(() => acha("Entrar pelo navegador") is not null), "não voltou à entrada"); exige(plat.P is null && !Directory.Exists(Path.Combine(pasta, "guardado")), "sobrou algo no aparelho"); var m = new Motor(b) { Passe = p }; try { await m.Pede("eu", onde: "app"); exige(false, "o passe ainda vale"); } catch (Erro x) { exige(x.Codigo == 401, x.Message); } });
    return true;
}, default);
GC.Collect(); GC.WaitForPendingFinalizers(); Console.WriteLine(ruins == 0 ? "TUDO CERTO" : $"{ruins} PROBLEMAS"); try { Directory.Delete(pasta, true); } catch { } Environment.Exit(ruins == 0 ? 0 : 1);

static IEnumerable<Control> OverlayDe(Window w) => w.GetVisualDescendants().OfType<Control>();

public static class Prova { public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).With(new FontManagerOptions { DefaultFamilyName = "avares://Tino.Nucleo/Assets/Fontes#Instrument Sans" }); }
sealed class Plat : IPlataforma { public string? P; public string Aparelho => "Prova (computador)"; public bool Celular { get; set; } public string? LePasse() => P; public void GuardaPasse(string? p) => P = p; public void Fala(string t, Action f) => f(); public void Cala() { } public void Avisa(string a, string b) => Console.WriteLine("  aviso do sistema: " + b); public string Alvo => "teste"; }
