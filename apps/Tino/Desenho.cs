using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;

namespace Tino;

/// <summary>Peças pequenas, para as telas ficarem só com o que é delas.</summary>
public static class U
{
    public static T Cor<T>(this T c, AvaloniaProperty p, string k) where T : StyledElement { c.Bind(p, new DynamicResourceExtension(k)); return c; }
    public static T Com<T>(this T c, Action<T> f) { f(c); return c; }
    public static T Cl<T>(this T c, params string[] k) where T : StyledElement { foreach (var x in k) c.Classes.Add(x); return c; }
    public static T Liga<T>(this T c, string k, bool v) where T : StyledElement { c.Classes.Set(k, v); return c; }
    public static T Em<T>(this T c, int col = 0, int lin = 0) where T : Control { Grid.SetColumn(c, col); Grid.SetRow(c, lin); return c; }
    public static T Cabe<T>(this T c, double e = 0, double t = 0, double d = 0, double b = 0) where T : Layoutable { c.Margin = new(e, t, d, b); return c; }
    public static T Diz<T>(this T c, string nome, bool dica = true) where T : Control { AutomationProperties.SetName(c, nome); if (dica && !App.Plataforma.Celular) ToolTip.SetTip(c, nome); return c; }

    public static TextBlock T(string t, double tam = 15, string cor = "t1", FontWeight peso = FontWeight.Normal, bool quebra = false) => new TextBlock { Text = t, FontSize = tam, FontWeight = peso, VerticalAlignment = VerticalAlignment.Center, TextTrimming = quebra ? TextTrimming.None : TextTrimming.CharacterEllipsis, TextWrapping = quebra ? TextWrapping.Wrap : TextWrapping.NoWrap, LineHeight = quebra ? Math.Round(tam * 1.45) : double.NaN }.Com(x => { if (cor.Length > 0) x.Cor(TextBlock.ForegroundProperty, cor); });
    /// <summary>Texto que herda a cor do botão em que está.</summary>
    public static TextBlock H(string t, double tam = 14, FontWeight? peso = null) => new() { Text = t, FontSize = tam, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = peso ?? FontWeight.Medium };
    public static StackPanel Col(double vao, params Control?[] f) => new StackPanel { Spacing = vao }.Com(p => p.Children.AddRange(f.Where(x => x is not null)!));
    public static StackPanel Lin(double vao, params Control?[] f) => new StackPanel { Spacing = vao, Orientation = Orientation.Horizontal }.Com(p => p.Children.AddRange(f.Where(x => x is not null)!));
    public static Grid Gr(string cols, params Control[] f) => new Grid { ColumnDefinitions = new(cols) }.Com(g => { for (var i = 0; i < f.Length; i++) g.Children.Add(f[i].Em(i)); });
    public static WrapPanel Quebra(double vao, params Control[] f) => new WrapPanel { ItemSpacing = vao, LineSpacing = vao }.Com(p => p.Children.AddRange(f));
    public static Border Traco() => new Border { Height = 1 }.Cor(Border.BackgroundProperty, "linha");
    public static Border Cartao(Control c, double folga = 20) => new Border { Child = c, Padding = new(folga) }.Cl("cartao");

    public static Control Ic(string nome, double tam = 18, string? cor = null, bool cheio = false)
    {
        var p = new Avalonia.Controls.Shapes.Path { Data = Geometry.Parse(Icones.Todos.GetValueOrDefault(nome, Icones.Todos["info"])), StrokeThickness = 1.8, StrokeLineCap = PenLineCap.Round, StrokeJoin = PenLineJoin.Round, Width = 24, Height = 24 };
        if (cor is not null) { p.Cor(Shape.StrokeProperty, cor); if (cheio) p.Cor(Shape.FillProperty, cor); } else p.Bind(Shape.StrokeProperty, p.GetObservable(TextElement.ForegroundProperty));
        return new Viewbox { Width = tam, Height = tam, Child = p, VerticalAlignment = VerticalAlignment.Center };
    }
    public static Control Gira(double tam = 16) => new Border { Child = Ic("refresh-cw", tam), Width = tam, Height = tam, RenderTransform = new RotateTransform(), VerticalAlignment = VerticalAlignment.Center }.Cl("gira");

    public static Button Bt(Control c, Action? f, params string[] cl) => new Button { Content = c }.Cl(cl).Com(b => { if (f is not null) b.Click += (_, e) => { e.Handled = true; f(); }; if (c is TextBlock { Text: { } n }) AutomationProperties.SetName(b, n); });
    public static Button Bt(string t, Action? f, params string[] cl) => Bt(H(t), f, cl).Diz(t, false);
    public static Button BtIc(string ic, string t, Action? f, params string[] cl) => Bt(Lin(8, Ic(ic, 16), H(t)), f, cl).Diz(t, false);
    public static Button So(string ic, string nome, Action? f, string cl = "ic", double tam = 18) => Bt(Ic(ic, tam), f, cl).Diz(nome);
    public static Button Item(string ic, string t, Action f, string? fim = null, params string[] cl) => Bt(Gr("Auto,*,Auto", Ic(ic, 17), H(t, 14, FontWeight.Normal).Cabe(12), fim is null ? new Panel() : T(fim, 12, "t3").Cabe(10)), f, ["item", .. cl]).Diz(t, false);

    public static Flyout Solta(this Button b, Func<Flyout, Control> faz, PlacementMode onde = PlacementMode.BottomEdgeAlignedLeft)
    {
        var fl = new Flyout { Placement = onde, FlyoutPresenterClasses = { "solto" } };
        b.Click += (_, _) => { fl.Content = faz(fl); fl.ShowAt(b); }; return fl;
    }
    public static ScrollViewer Rola(Control c) => new() { Content = c, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    public static string Quando(DateTimeOffset t) { var s = (DateTimeOffset.Now - t).TotalSeconds; return s < 60 ? "agora" : s < 3600 ? $"há {Math.Round(s / 60)} min" : s < 86400 ? $"há {Math.Round(s / 3600)} h" : t.ToLocalTime().ToString("dd 'de' MMM", Pt); }
    public static readonly System.Globalization.CultureInfo Pt = new("pt-BR");
    /// <summary>Pede confirmação no próprio botão: o primeiro toque pergunta, o segundo faz.</summary>
    public static Button Apagar(string nome, Action f, string cl = "ic")
    {
        var b = So("trash-2", $"Apagar {nome}", null, cl, 16); var pronto = false;
        b.Click += (_, e) => { e.Handled = true; if (pronto) { f(); return; } pronto = true; b.Classes.Remove(cl); b.Cl("b", "peq", "perigo"); b.Content = H("Apagar mesmo", 13); DispatcherTimer.RunOnce(() => { if (!pronto) return; pronto = false; b.Classes.Remove("b"); b.Classes.Remove("peq"); b.Classes.Remove("perigo"); b.Cl(cl); b.Content = Ic("trash-2", 16); }, TimeSpan.FromSeconds(4)); };
        return b;
    }
}

/// <summary>O Tino: um balão com um olho. O que o olho faz acompanha o que o modelo está fazendo.</summary>
public sealed class Olho : Control
{
    public static readonly StyledProperty<string> EstadoProperty = AvaloniaProperty.Register<Olho, string>(nameof(Estado), "parado");
    public static readonly StyledProperty<IBrush?> CorpoProperty = AvaloniaProperty.Register<Olho, IBrush?>(nameof(Corpo));
    public string Estado { get => GetValue(EstadoProperty); set => SetValue(EstadoProperty, value); }
    public IBrush? Corpo { get => GetValue(CorpoProperty); set => SetValue(CorpoProperty, value); }
    static readonly Geometry Balao = Geometry.Parse("M128 20A108 108 0 1 1 128 236H32A12 12 0 0 1 20 224V128A108 108 0 0 1 128 20Z");
    static readonly IBrush Sol = new SolidColorBrush(Color.Parse("#ffb800")), Tinta = new SolidColorBrush(Color.Parse("#17161a"));
    readonly DispatcherTimer _t; double _x, _y, _px, _py, _pisca = 1; long _ini = Environment.TickCount64; readonly bool _vivo;
    static Olho() => AffectsRender<Olho>(EstadoProperty, CorpoProperty);
    public Olho(double tam, bool vivo = false)
    {
        Width = Height = tam; _vivo = vivo; VerticalAlignment = VerticalAlignment.Center; this.Cor(CorpoProperty, "t1");
        _t = new() { Interval = TimeSpan.FromMilliseconds(33) }; _t.Tick += (_, _) => Passo();
        AttachedToVisualTree += (_, _) => { if (_vivo) { _t.Start(); if (TopLevel.GetTopLevel(this) is { } j) j.PointerMoved += Segue; } };
        DetachedFromVisualTree += (_, e) => { _t.Stop(); if (e.RootVisual is TopLevel j) j.PointerMoved -= Segue; };
    }
    void Segue(object? _, PointerEventArgs e) { var p = e.GetPosition(this); double dx = p.X - Width / 2, dy = p.Y - Height / 2, d = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), f = Math.Min(1, d / 220); _px = dx / d * f; _py = dy / d * f; }
    void Passo()
    {
        if (!IsEffectivelyVisible) return;
        var s = (Environment.TickCount64 - _ini) / 1000.0; double ax = _px * 20, ay = _py * 20;
        if (Estado == "pensa") { ax = Math.Cos(s * 2.6) * 18; ay = -10 + Math.Sin(s * 2.6) * 10; }
        else if (Estado is "procura" or "le") { ax = Math.Sin(s * 3.2) * 22; ay = Estado == "le" ? 12 : 0; }
        else if (Estado is "escreve" or "roda") { ax = Math.Sin(s * 5) * 12; ay = 16; }
        else if (Estado == "espera") { ax = 0; ay = Math.Sin(s * 2) * 4; }
        var nx = _x + (ax - _x) * .22; var ny = _y + (ay - _y) * .22; var c = s % 4.6; var np = c < .16 ? Math.Abs(c - .08) / .08 : 1;
        if (Math.Abs(nx - _x) + Math.Abs(ny - _y) < .05 && np == _pisca) return; _x = nx; _y = ny; _pisca = np; InvalidateVisual();
    }
    public override void Render(DrawingContext g)
    {
        var e = Width / 256; using var _ = g.PushTransform(Matrix.CreateScale(e, e));
        g.DrawGeometry(Corpo, null, Balao);
        using (g.PushTransform(Matrix.CreateTranslation(-150, -106) * Matrix.CreateScale(1, Math.Max(.06, _pisca)) * Matrix.CreateTranslation(150, 106)))
        { g.DrawEllipse(Sol, null, new Point(150, 106), 46, 46); g.DrawEllipse(Tinta, null, new Point(150 + (_vivo ? _x : 12), 106 + (_vivo ? _y : -10)), 21, 21); }
    }
}
