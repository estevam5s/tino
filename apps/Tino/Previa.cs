using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace Tino;

/// <summary>Prepara a página criada para abrir sozinha: sem rede, sem formulário para fora e sem a conta da pessoa.</summary>
public static class Cena
{
    const string V = "0.188.0";
    static readonly Regex Cdn = new(@"https?://(?:unpkg\.com|cdn\.jsdelivr\.net/npm|esm\.sh|cdn\.skypack\.dev)/three(?:@[\w.-]+)?/(?:build/three\.(?:module(?:\.min)?|min)\.js|examples/jsm/)?");
    public static bool Usa(string t) => Regex.IsMatch(t, @"from\s*[""']three[""']|from\s*[""']https?:[^""']*three");
    static string NoComeco(string t, string x) => Regex.Match(t, "<head[^>]*>", RegexOptions.IgnoreCase) is { Success: true } m ? t.Insert(m.Index + m.Length, x) : Regex.Match(t, "^\\s*<!doctype[^>]*>", RegexOptions.IgnoreCase) is { Success: true } d ? t.Insert(d.Index + d.Length, x) : x + t;
    public static string ComTres(string t, string? origem = null)
    {
        if (!Usa(t)) return t; var c = $"https://cdn.jsdelivr.net/npm/three@{V}/"; var mapa = origem is null ? new Dictionary<string, string> { ["three"] = c + "build/three.module.min.js", ["three/addons/"] = c + "examples/jsm/" } : new() { ["three"] = origem + "/vendor/three.js", ["three/addons/controls/OrbitControls.js"] = origem + "/vendor/orbita.js", ["three/examples/jsm/controls/OrbitControls.js"] = origem + "/vendor/orbita.js" };
        return NoComeco(Cdn.Replace(Regex.Replace(t, @"<script[^>]*type=[""']importmap[""'][^>]*>[\s\S]*?</script>", "", RegexOptions.IgnoreCase), m => m.Value.Contains("examples/jsm") ? "three/addons/" : "three"), $"<script type=\"importmap\">{JsonSerializer.Serialize(new { imports = mapa })}</script>");
    }
    const string Avisa = "<script>(function(){var n=0,m=function(t){if(n++<3&&window.invokeCSharpAction)window.invokeCSharpAction('erro:'+String(t||'Um script da página não carregou.').slice(0,400))};addEventListener('error',function(e){m(e.message&&e.message+(e.lineno?' (linha '+e.lineno+')':''))},true);addEventListener('unhandledrejection',function(e){m(e.reason&&(e.reason.message||e.reason))})})()</script>";
    /// <summary>A regra de segurança entra antes de qualquer script da página: só roda o que veio nela e o three.js do Tino.</summary>
    public static string Isola(Criacao c, string origem)
    {
        var t = c.Tipo == "svg" ? $"<!doctype html><meta charset=\"utf-8\"><style>html,body{{margin:0;height:100%;background:#fff}}body{{display:grid;place-items:center}}svg{{max-width:96vw;max-height:96vh}}</style>{c.Texto}" : ComTres(c.Texto, origem); var csp = $"<meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; script-src 'unsafe-inline' 'unsafe-eval' blob: {origem}/vendor/; style-src 'unsafe-inline'; img-src data: blob:; font-src data:; media-src data: blob:; worker-src blob:; connect-src data: blob:; form-action 'none'; base-uri 'none'\">";
        var d = Regex.Match(t, "^\\s*<!doctype[^>]*>", RegexOptions.IgnoreCase); return d.Success ? t.Insert(d.Length, csp + Avisa) : "<!doctype html>" + csp + Avisa + t;
    }
}

public sealed class PainelPrevia : UserControl
{
    readonly Casca _c; readonly Criacao _p; readonly ContentControl _corpo = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch }; readonly ContentControl _falha = new(); readonly Button _amp; readonly StackPanel _abas = U.Lin(2); Control? _web; bool _codigo;
    public bool Cheio { get; private set; }
    /// <summary>Origem de mentira, que não existe na internet: separa a página de tudo e deixa o erro dela legível.</summary>
    static readonly Uri Quadro0 = new("https://pagina.tino.invalid/");
    bool Pagina => _p.Tipo is "html" or "htm" or "svg";
    bool Ve => _p.Imagem is not null || Pagina || _p.Tipo is "md" or "markdown" or "csv" or "tsv";
    string Nome => _p.Arquivo is { } a ? a.Nome.Split('/')[^1] : $"{(Estado.Slug(_p.Titulo) is { Length: > 0 } s ? s : "criacao")}.{_p.Tipo switch { "markdown" => "md", "javascript" => "js", "python" => "py", var x => x }}";

    public PainelPrevia(Casca c, Criacao p)
    {
        _c = c; _p = p; var b = U.Lin(0); _amp = U.So("maximize-2", "Ocupar a tela", () => { Cheio = !Cheio; _amp!.Content = U.Ic(Cheio ? "minimize-2" : "maximize-2"); _c.Arranja(); });
        if (Ve && p.Imagem is null) b.Children.Add(_abas); if (p.Imagem is null) b.Children.Add(U.So("copy", "Copiar", () => { _ = c.Copia(p.Texto); c.Estado.Avisar("Copiado."); }));
        if (Pagina) b.Children.Add(U.So("external-link", "Abrir no navegador", () => _ = NoNavegador())); if (p.Arquivo is null) b.Children.Add(U.So("save", "Guardar na Biblioteca", () => _ = c.Estado.Faz(async () => { await c.Estado.Motor.Grava($"{Motor.Criacoes}/{Nome}", p.Texto); c.Estado.Avisar("Guardado na Biblioteca."); })));
        b.Children.Add(U.So("download", "Baixar", () => _ = c.Salva(Nome, p.Imagem ?? Encoding.UTF8.GetBytes(p.Tipo == "html" && p.Arquivo is null ? Cena.ComTres(p.Texto) : p.Texto)))); b.Children.Add(_amp); b.Children.Add(U.So("x", "Fechar", c.Fecha));
        var pe = U.T(p.Imagem is not null ? "Imagem" : Md.NomeLingua(p.Tipo) + (!Pagina ? "" : Cena.Usa(p.Texto) ? ", cena 3D com three.js, isolada da sua conta" : ", roda isolado, sem acesso à internet nem à sua conta"), 12.5, "t3");
        Content = new Border { BorderThickness = new(1, 0, 0, 0), Child = new Grid { RowDefinitions = new("54,Auto,*,40"), Children = { new Border { Padding = new(16, 0, 8, 0), BorderThickness = new(0, 0, 0, 1), Child = U.Gr("*,Auto", U.T(p.Titulo, 14.5, peso: FontWeight.SemiBold), b) }.Cor(Border.BorderBrushProperty, "linha"), _falha.Em(0, 1), _corpo.Em(0, 2), new Border { Padding = new(16, 0), BorderThickness = new(0, 1, 0, 0), Child = pe }.Cor(Border.BorderBrushProperty, "linha").Em(0, 3) } } }.Cor(Border.BackgroundProperty, "papel").Cor(Border.BorderBrushProperty, "linha");
        Abas(); Mostra();
    }
    /// <summary>Em janela larga fica ao lado e dá para ampliar; estreita já ocupa tudo.</summary>
    public void Solta(bool larga) => _amp.IsVisible = larga;
    /// <summary>O quadro da página é do sistema e fica por cima de tudo: some enquanto há uma janela aberta.</summary>
    public void Esconde(bool v) { if (_web is not null) _web.IsVisible = !v; }
    void Abas() { _abas.Children.Clear(); foreach (var (n, v) in new[] { ("Ver", false), ("Código", true) }) _abas.Children.Add(U.Bt(U.H(n, 13), () => { _codigo = v; Abas(); Mostra(); }, "fraco").Liga("aqui", _codigo == v).Com(b => { b.Height = 30; b.Padding = new(11, 0); })); }
    void Mostra()
    {
        if (_p.Imagem is { } im) { try { _corpo.Content = new Image { Source = new Bitmap(new MemoryStream(im)), Margin = new(18), StretchDirection = StretchDirection.DownOnly }; } catch (Exception) { _corpo.Content = U.T("Esta imagem não abre aqui. Baixe o arquivo.", 14, "t3").Cabe(20); } return; }
        if (_codigo || !Ve) { _corpo.Content = new ScrollViewer { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled, Content = new Texto { Inlines = null, Text = _p.Texto.Length > 200_000 ? _p.Texto[..200_000] : _p.Texto, FontSize = 13, LineHeight = 21, Margin = new(20) }.Cor(TextBlock.FontFamilyProperty, "Mono") }; return; }
        if (Pagina) { _corpo.Content = _web ??= Quadro(); return; }
        _corpo.Content = _p.Tipo is "csv" or "tsv" ? U.Rola(Md.Faz(Tabela(_p.Texto, _p.Tipo)).Cabe(20, 12, 20, 20)) : U.Rola(Md.Faz(_p.Texto, _c.Estado.Ajustes.Letra, null, t => _ = _c.Copia(t)).Cabe(24, 20, 24, 30));
    }
    Control Quadro()
    {
        Control sem(string t) => U.Col(14, U.T(t, 14.5, "t3", quebra: true).Com(x => x.TextAlignment = TextAlignment.Center), U.Bt("Abrir no navegador", () => _ = NoNavegador(), "b", "b1").Com(b => b.HorizontalAlignment = HorizontalAlignment.Center)).Com(x => { x.MaxWidth = 380; x.VerticalAlignment = VerticalAlignment.Center; x.Margin = new(20); });
        if (_c.Estado.Plataforma.Alvo == "teste") return sem("Este computador não tem o componente que mostra páginas dentro do aplicativo.");
        try
        {
            var w = new NativeWebView(); var html = Cena.Isola(_p, _c.Estado.Motor.Base);
            // a página não leva o quadro para endereço nenhum: seria um jeito de mandar dados para fora
            w.NavigationStarted += (_, a) => { if (a.Request is { } u && u.Scheme is not ("about" or "data") && u != Quadro0) a.Cancel = true; }; w.NewWindowRequested += (_, a) => a.Handled = true;
            w.WebMessageReceived += (_, a) => { if (a.Body is { } t && t.StartsWith("erro:")) Dispatcher.UIThread.Post(() => Falhou(t[5..Math.Min(t.Length, 405)])); };
            w.AdapterCreated += (_, _) => Dispatcher.UIThread.Post(() => w.NavigateToString(html, Quadro0)); return w;
        }
        catch (Exception) { return sem("Este computador não tem o componente que mostra páginas dentro do aplicativo."); }
    }
    void Falhou(string t)
    {
        if (_falha.Content is not null) return; var g = U.Gr("Auto,*,Auto", U.Ic("triangle-alert", 16, "alerta"), U.T($"Esta criação deu erro: {t}", 13.5).Cabe(10, 0, 10), _c.NaConversa ? U.Bt("Consertar", () => { _falha.Content = null; _c.Conserta($"A criação \"{_p.Titulo}\" deu este erro ao abrir:\n\n{t}\n\nAche a causa, corrija e mande o arquivo inteiro de novo."); }, "b", "peq") : new Panel()); _falha.Content = new Border { Padding = new(16, 8), Child = g }.Cor(Border.BackgroundProperty, "alertaf");
    }
    async Task NoNavegador()
    {
        try { var d = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "tino"); Directory.CreateDirectory(d); foreach (var v in Directory.GetFiles(d)) if (File.GetLastWriteTimeUtc(v) < DateTime.UtcNow.AddDays(-1)) File.Delete(v); var f = System.IO.Path.Combine(d, $"{Estado.Slug(_p.Titulo)}-{DateTime.Now:HHmmss}.html"); await File.WriteAllTextAsync(f, Cena.Isola(_p, _c.Estado.Motor.Base)); if (TopLevel.GetTopLevel(this) is { } j && !(await j.StorageProvider.TryGetFileFromPathAsync(new Uri(f)) is { } sf && await j.Launcher.LaunchFileAsync(sf))) _c.Estado.Avisar("Não consegui abrir o navegador. Use Baixar."); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { _c.Estado.Avisar("Não consegui preparar o arquivo."); }
    }
    public static string Tabela(string t, string tipo)
    {
        var l = t.Trim().Split('\n').Take(300).ToList(); if (l.Count == 0) return ""; var s = tipo == "tsv" ? '\t' : l[0].Count(c => c == ';') > l[0].Count(c => c == ',') ? ';' : ',';
        List<string> parte(string x) { var r = new List<string>(); var b = new StringBuilder(); var q = false; for (var i = 0; i < x.Length; i++) { var c = x[i]; if (c == '"') { if (q && i + 1 < x.Length && x[i + 1] == '"') { b.Append('"'); i++; } else q = !q; } else if (c == s && !q) { r.Add(b.ToString()); b.Clear(); } else if (c != '\r') b.Append(c); } r.Add(b.ToString()); return [.. r.Take(40).Select(v => v.Replace("|", "\\|").Trim())]; }
        var m = l.Select(parte).ToList(); var n = m.Max(x => x.Count); string linha(List<string> x) => "| " + string.Join(" | ", Enumerable.Range(0, n).Select(i => i < x.Count ? x[i] : "")) + " |"; return string.Join('\n', [linha(m[0]), "|" + string.Concat(Enumerable.Repeat(" --- |", n)), .. m.Skip(1).Select(linha)]);
    }
}
