using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;

namespace Tino;

public partial class App : Application
{
    /// <summary>Cada sistema põe aqui a sua versão antes de abrir.</summary>
    public static IPlataforma Plataforma { get; set; } = new SemPlataforma();
    /// <summary>Outro servidor, só para provas.</summary>
    public static string? Servidor { get; set; }
    public static string? Pasta { get; set; }
    /// <summary>Traz a janela para a frente: usado quando a pessoa abre o aplicativo de novo.</summary>
    public static Action? Mostra { get; private set; }
    public static Casca? Tela { get; private set; }
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    public static void Tema(string t) { if (Current is { } a) a.RequestedThemeVariant = t switch { "claro" => ThemeVariant.Light, "escuro" => ThemeVariant.Dark, _ => ThemeVariant.Default }; }

    public static Casca Monta() { var e = new Estado(new Motor(Servidor), Plataforma, Pasta); e.Guardado.Ligado = e.Ajustes.Guardar; Tema(e.Ajustes.Tema); return Tela = new Casca(e); }
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d) Janela(d);
        else if (ApplicationLifetime is IActivityApplicationLifetime a) a.MainViewFactory = () => { Tela?.Estado.Para(); return Monta(); };
        else if (ApplicationLifetime is ISingleViewApplicationLifetime s) s.MainView = Monta();
        // o celular congela a ligação em segundo plano: ao voltar, lê de novo
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime && this.TryGetFeature<IActivatableLifetime>() is { } l) l.Activated += (_, x) => { if (x.Kind == ActivationKind.Background && Tela?.Estado is { } e && e.Motor.Passe is not null) _ = e.LeSessoes(); };
        base.OnFrameworkInitializationCompleted();
    }

    void Janela(IClassicDesktopStyleApplicationLifetime d)
    {
        var c = Monta(); var a = c.Estado.Ajustes; var sair = false; using var ic = AssetLoader.Open(new("avares://Tino.Nucleo/Assets/icone.png")); var icone = new WindowIcon(ic);
        var w = new Window { Title = "Tino", Icon = icone, Content = c, Width = 1240, Height = 800, MinWidth = 360, MinHeight = 480, WindowStartupLocation = WindowStartupLocation.CenterScreen }; d.MainWindow = w; d.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        if (a.Janela.Split(',') is { Length: 3 } p && double.TryParse(p[0], out var x) && double.TryParse(p[1], out var y)) { w.Width = Math.Clamp(x, 360, 4000); w.Height = Math.Clamp(y, 480, 3000); if (p[2] == "1") w.WindowState = WindowState.Maximized; }
        void mostra() { w.Show(); if (w.WindowState == WindowState.Minimized) w.WindowState = WindowState.Normal; w.Activate(); } void fecha() { sair = true; d.Shutdown(); }
        Mostra = mostra; w.Closing += (_, e) => { if (w.WindowState != WindowState.Minimized) a.Janela = $"{(int)w.Width},{(int)w.Height},{(w.WindowState == WindowState.Maximized ? 1 : 0)}"; if (!sair && a.Fundo && e.CloseReason is WindowCloseReason.WindowClosing) { e.Cancel = true; w.Hide(); } }; w.Closed += (_, _) => d.Shutdown(); d.ShutdownRequested += (_, _) => sair = true;
        NativeMenuItem item(string t, Action f) { var i = new NativeMenuItem(t); i.Click += (_, _) => f(); return i; }
        try { var t = new TrayIcon { Icon = icone, ToolTipText = "Tino", Menu = [item("Abrir o Tino", mostra), item("Nova conversa", () => { mostra(); if (c.Rota.Length > 0) c.Novo(); }), new NativeMenuItemSeparator(), item("Sair", fecha)] }; t.Clicked += (_, _) => mostra(); void v() => t.IsVisible = a.Fundo; v(); a.Mudou += v; TrayIcon.SetIcons(this, [t]); } catch (Exception) { /* alguns ambientes Linux não têm bandeja */ }
        if (this.TryGetFeature<IActivatableLifetime>() is { } l) l.Activated += (_, k) => { if (k.Kind == ActivationKind.Reopen) mostra(); };
    }
}
