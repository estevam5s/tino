using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace Tino;

/// <summary>A caixa de escrever: texto, anexos, modo, modelo e os pedidos prontos com "/".</summary>
public sealed class Compositor : UserControl
{
    readonly Estado _e; readonly string _guarda; readonly TextBox _t; readonly WrapPanel _an = new() { ItemSpacing = 8, LineSpacing = 8, Margin = new(12, 12, 12, 0), IsVisible = false }; readonly TextBlock _nota; readonly StackPanel _modo = new() { Orientation = Orientation.Horizontal }; readonly Button _manda, _mod; readonly Popup _lista; readonly StackPanel _achados = new(); readonly DispatcherTimer _rasc;
    readonly List<Anexo> _anexos = []; int _i; bool _indo, _viva; string _m = "conversa", _modelo; readonly PlacementMode _lado;
    public required Func<string, List<Anexo>, Task> Envia { get; init; }
    public Action? Parar { get; init; }
    public Action<string>? MudaModelo { get; init; }
    public Action<string>? MudaModo { get; init; }
    public string Dica { get; set; } = "Pergunte qualquer coisa";

    public Compositor(Estado e, string guarda, string modelo, string modo = "conversa", bool cima = true)
    {
        _e = e; _guarda = guarda; _modelo = modelo; _m = modo; _lado = cima ? PlacementMode.TopEdgeAlignedLeft : PlacementMode.BottomEdgeAlignedLeft; var cel = e.Plataforma.Celular;
        _t = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MaxHeight = 220, MinHeight = 52, FontSize = 16, Padding = new(16, 15, 16, 4), Text = e.Ajustes.Rascunho(guarda) }.Cl("nu").Diz("Mensagem", false);
        _nota = U.T("", 13, "alerta", quebra: true).Cabe(16, 0, 16, 4); _nota.IsVisible = false;
        _rasc = new() { Interval = TimeSpan.FromMilliseconds(700) }; _rasc.Tick += (_, _) => { _rasc.Stop(); e.Ajustes.Rascunho(_guarda, _t.Text ?? ""); };
        _t.TextChanged += (_, _) => { _rasc.Stop(); _rasc.Start(); _i = 0; Achados(); Botao(); };
        _t.AddHandler(KeyDownEvent, Tecla, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _manda = U.Bt(U.Ic("arrow-up"), () => { if (_viva && Vazio) Parar?.Invoke(); else _ = Vai(); }, "manda");
        var mais = U.So("plus", "Anexar e escolher o modo", null, tam: 20); mais.Solta(Menu, _lado);
        _mod = new Button { Height = 36, Padding = new(10, 0), MaxWidth = cel ? 170 : 280 }.Cl("fraco"); EscolheModelo.Liga(_mod, e, () => _modelo, v => { _modelo = v; Modelo(); MudaModelo?.Invoke(v); }, () => _m, cima ? PlacementMode.TopEdgeAlignedRight : PlacementMode.BottomEdgeAlignedRight);
        _lista = new() { Child = new Border { Padding = new(6), CornerRadius = new(16), BorderThickness = new(1), MaxHeight = 300, Child = U.Rola(_achados) }.Cor(Border.BackgroundProperty, "papel").Cor(Border.BorderBrushProperty, "linha").Cor(Border.BoxShadowProperty, "sombra2"), Placement = cima ? PlacementMode.Top : PlacementMode.Bottom, IsLightDismissEnabled = true };
        var caixa = new Border { Child = U.Col(0, _an, _t, _nota, U.Gr("Auto,Auto,*,Auto,Auto", mais, _modo.Cabe(4), new Panel(), _mod, _manda.Cabe(4)).Com(g => g.Margin = new(8, 2, 8, 8))) }.Cl("caixa"); _lista.PlacementTarget = caixa;
        Content = new Panel { Children = { caixa, _lista } };
        DragDrop.SetAllowDrop(this, true); DragDrop.AddDragOverHandler(this, (_, a) => a.DragEffects = a.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None); DragDrop.AddDropHandler(this, (_, a) => { if (a.DataTransfer.TryGetFiles() is { } f) _ = Anexa(f); });
        AttachedToVisualTree += (_, _) => { _e.MudouModelos += Modelo; _t.PlaceholderText = Dica; if (!cel) Foca(); }; DetachedFromVisualTree += (_, _) => { _e.MudouModelos -= Modelo; if (_rasc.IsEnabled) { _rasc.Stop(); e.Ajustes.Rascunho(_guarda, _t.Text ?? ""); } };
        Modelo(); Modo(); Botao();
    }

    bool Vazio => string.IsNullOrWhiteSpace(_t.Text) && _anexos.Count == 0;
    public string ModoAtual => _m;
    public string ModeloAtual => _modelo;
    public void Viva(bool v, string? dica = null) { _viva = v; if (dica is not null) { Dica = dica; Modo(); } Botao(); }
    public void Foca() => Dispatcher.UIThread.Post(() => _t.Focus(), DispatcherPriority.Background);
    /// <summary>Põe um pedido na caixa e marca o pedaço que a pessoa completa.</summary>
    public void Poe(string t, List<Anexo>? a = null) { _t.Text = t; if (a is not null) { _anexos.Clear(); _anexos.AddRange(a); Anexos(); } Dispatcher.UIThread.Post(() => { _t.Focus(); var i = t.IndexOf("___", StringComparison.Ordinal); if (i >= 0) { _t.SelectionStart = i; _t.SelectionEnd = i + 3; } else _t.CaretIndex = t.Length; }, DispatcherPriority.Background); }
    public void PoeModo(string m) { _m = m; Modo(); MudaModo?.Invoke(m); }

    void Botao() { var para = _viva && Vazio; _manda.Content = para ? U.Ic("square", 14, cheio: false) : U.Ic("arrow-up"); _manda.Diz(para ? "Parar a resposta" : "Enviar"); _manda.IsEnabled = para || !_indo && !Vazio; }
    void Modelo() { var m = _e.AchaModelo(_modelo); var esf = _modelo.Contains('#') ? _modelo.Split('#')[1] : null; _mod.Content = U.Gr("Auto,*,Auto,Auto", m?.Provedor == "ollama" ? U.Ic("cpu", 14).Cabe(0, 0, 6) : new Panel(), U.H(_e.NomeModelo(_modelo), 13.5, FontWeight.Normal), esf is null || _e.Plataforma.Celular ? new Panel() : U.T(Estado.Esforco.GetValueOrDefault(esf, esf), 13, "t3").Cabe(6), U.Ic("chevron-down", 14).Cabe(6)); _mod.Diz($"Modelo: {_e.NomeModelo(_modelo)}"); Nota(); }
    void Modo()
    {
        _modo.Children.Clear(); var f = _e.Ferramenta(_m); _t.PlaceholderText = f?.Dica ?? Dica; if (_m == "conversa") return;
        _modo.Children.Add(U.Bt(U.Lin(6, U.Ic(f is null ? Estado.Modos.First(x => x.Id == _m || x.Id == "agente").Icone : IcFerr(f.Icone), 16), _e.Plataforma.Celular ? null : U.H(_e.NomeModo(_m), 13.5), U.Ic("x", 13)), () => PoeModo("conversa"), "modo").Diz($"Sair do modo {_e.NomeModo(_m)}"));
    }
    public static string IcFerr(string n) => n switch { "cubo" => "box", "slides" => "presentation", "lupa" => "telescope", "martelo" => "hammer", "documento" => "file-type", "planilha" => "table-2", "grafico" => "chart-column", "lingua" => "languages", "pena" => "pencil", "livro" => "lightbulb", "codigo" or "aft" => "code-xml", "tela" => "monitor", "maquina" => "bot", _ => "message-circle" };

    Control Menu(Flyout fl)
    {
        var p = U.Col(1, U.Item("paperclip", "Anexar arquivo ou imagem", () => { fl.Hide(); _ = Escolhe(); }), U.Item("file-text", "Pedidos prontos", () => { fl.Hide(); Poe("/"); }, "/"), U.Traco().Cabe(4, 6, 4, 6)); p.Width = 330;
        foreach (var (id, n, c, ic) in Estado.Modos) p.Children.Add(U.Bt(U.Gr("Auto,*,Auto", U.Ic(ic, 17), U.Col(1, U.H(n, 14), U.T(c, 12.5, "t3", quebra: true)).Cabe(12), _m == id ? U.Ic("check", 16) : new Panel()), () => { fl.Hide(); PoeModo(id); Foca(); }, "item").Diz(n, false));
        if (_e.Ferramentas.Length > 0) { p.Children.Add(U.Traco().Cabe(4, 6, 4, 6)); var g = new UniformGrid { Columns = 2 }; foreach (var f in _e.Ferramentas) g.Children.Add(U.Item(IcFerr(f.Icone), f.Nome, () => { fl.Hide(); PoeModo(f.Id); Foca(); }, null, _m == f.Id ? ["aqui"] : [])); p.Children.Add(g); }
        return p;
    }

    // ---------- pedidos prontos ----------
    List<PedidoPronto> _op = [];
    void Achados()
    {
        var x = _t.Text ?? ""; _op = x.StartsWith('/') && x.Skip(1).All(char.IsLetter) ? [.. _e.Pedidos.Where(p => p.Nome.StartsWith(x[1..], StringComparison.OrdinalIgnoreCase))] : []; _achados.Children.Clear();
        for (var k = 0; k < _op.Count; k++) { var p = _op[k]; _achados.Children.Add(U.Bt(U.Gr("96,*", U.H("/" + p.Nome), U.H(p.Titulo, 14, FontWeight.Normal)), () => Usa(p), "item").Liga("aqui", k == _i).Diz(p.Titulo, false)); }
        if (_lista.Child is Border b) b.Width = Math.Max(260, Bounds.Width); _lista.IsOpen = _op.Count > 0 && IsKeyboardFocusWithin;
    }
    void Usa(PedidoPronto p) { _lista.IsOpen = false; if (p.Modo is not null) PoeModo(p.Modo); Poe(p.Texto); }
    void Tecla(object? s, KeyEventArgs a)
    {
        if (_lista.IsOpen)
        {
            if (a.Key is Key.Down or Key.Up) { _i = (_i + (a.Key == Key.Down ? 1 : _op.Count - 1)) % _op.Count; for (var k = 0; k < _achados.Children.Count; k++) _achados.Children[k].Liga("aqui", k == _i); _achados.Children[_i].BringIntoView(); a.Handled = true; return; }
            if (a.Key is Key.Enter or Key.Tab) { Usa(_op[_i]); a.Handled = true; return; }
            if (a.Key == Key.Escape) { _t.Text = ""; a.Handled = true; return; }
        }
        // no celular, Enter pula a linha, como nos outros aplicativos de conversa
        if (a.Key == Key.Enter && (a.KeyModifiers & KeyModifiers.Shift) == 0 && !_e.Plataforma.Celular) { a.Handled = true; _ = Vai(); return; }
        if (a.Key == Key.V && a.KeyModifiers is KeyModifiers.Control or KeyModifiers.Meta && TopLevel.GetTopLevel(this)?.Clipboard is { } c) _ = Cola(c);
    }
    async Task Cola(IClipboard c)
    {
        try { if (await c.TryGetFilesAsync() is { Length: > 0 } f) { await Anexa(f); return; } if (await c.TryGetTextAsync() is { Length: > 0 }) return; if (await c.TryGetBitmapAsync() is { } b) { using var m = new MemoryStream(); b.Save(m, new PngBitmapEncoderOptions()); Junta(new($"imagem-{DateTime.Now:HHmmss}.png", "data:image/png;base64," + Convert.ToBase64String(m.ToArray()), m.Length, "imagem")); } } catch (Exception) { }
    }

    // ---------- anexos ----------
    static readonly string[] TextoExt = [.. "txt md csv tsv json jsonl xml htm html css js jsx mjs ts tsx py java php rb go rs c h cpp cs sql sh yml yaml toml ini log aft vue svelte tex srt".Split(' ')];
    async Task Escolhe() { if (TopLevel.GetTopLevel(this) is { } j) await Anexa(await j.StorageProvider.OpenFilePickerAsync(new() { Title = "Anexar", AllowMultiple = true })); }
    async Task Anexa(IEnumerable<IStorageItem> l)
    {
        foreach (var x in l.OfType<IStorageFile>()) try
            {
                if (((await x.GetBasicPropertiesAsync()).Size ?? 0) > 6_000_000) { _e.Avisar($"{x.Name} passa de 6 MB."); continue; }
                using var s = await x.OpenReadAsync(); using var m = new MemoryStream(); await s.CopyToAsync(m); var ext = System.IO.Path.GetExtension(x.Name).TrimStart('.').ToLowerInvariant();
                if (m.Length > 6_000_000) { _e.Avisar($"{x.Name} passa de 6 MB."); continue; }
                var (k, mime) = ext switch { "png" or "gif" or "webp" => ("imagem", "image/" + ext), "jpg" or "jpeg" => ("imagem", "image/jpeg"), "pdf" => ("pdf", "application/pdf"), _ when TextoExt.Contains(ext) => ("texto", "text/plain"), _ => ("", "") };
                if (k.Length == 0) { _e.Avisar($"{x.Name}: envie imagem, PDF ou arquivo de texto."); continue; }
                Junta(new(x.Name, $"data:{mime};base64,{Convert.ToBase64String(m.ToArray())}", m.Length, k));
            }
            catch (Exception) { _e.Avisar($"Não consegui ler {x.Name}."); }
    }
    void Junta(Anexo a) { if (_anexos.Sum(x => x.Tam) + a.Tam > 10_000_000) { _e.Avisar("Os anexos somam mais de 10 MB."); return; } _anexos.Add(a); Anexos(); }
    void Anexos()
    {
        _an.Children.Clear(); foreach (var a in _anexos) { Control v = U.Ic("file-text", 16, "t3"); if (a.Tipo == "imagem" && Foto(a.Uri, 64) is { } b) v = new Border { Width = 32, Height = 32, CornerRadius = new(7), ClipToBounds = true, Child = new Image { Source = b, Stretch = Stretch.UniformToFill } }; _an.Children.Add(new Border { CornerRadius = new(12), BorderThickness = new(1), Padding = new(8, 4, 4, 4), Child = U.Lin(8, v, U.T(a.Nome, 13).Com(t => t.MaxWidth = 170), U.So("x", $"Tirar {a.Nome}", () => { _anexos.Remove(a); Anexos(); }, "mi", 14)) }.Cor(Border.BackgroundProperty, "f1").Cor(Border.BorderBrushProperty, "linha")); }
        _an.IsVisible = _anexos.Count > 0; Nota(); Botao();
    }
    public static Bitmap? Foto(string uri, int largura) { try { return Bitmap.DecodeToWidth(new MemoryStream(Convert.FromBase64String(uri[(uri.IndexOf(',') + 1)..])), largura); } catch (Exception) { return null; } }
    Anexo? Cego() { if (_m == "agente" || _e.Ferramenta(_m)?.Maquina == true || _e.AchaModelo(_modelo) is not { } m) return null; return _anexos.FirstOrDefault(a => a.Tipo == "imagem" && !m.Imagem || a.Tipo == "pdf" && !m.Pdf); }
    void Nota() { var c = Cego(); _nota.IsVisible = c is not null; _nota.Text = c?.Tipo == "imagem" ? "O modelo escolhido não entende imagem." : "O modelo escolhido não lê PDF."; }

    public async Task Vai()
    {
        if (_indo || Vazio) return; if (Cego() is { } c) { _e.Avisar(c.Tipo == "imagem" ? "Este modelo não entende imagem. Escolha um com o olho na lista." : "Este modelo não lê PDF. Copie o texto ou use o modo Agente."); return; }
        var t = _t.Text ?? ""; var a = _anexos.ToList(); _indo = true; _t.Text = ""; _anexos.Clear(); Anexos();
        try { await Envia(t, a); _e.Ajustes.Rascunho(_guarda, ""); } catch (Erro x) { _t.Text = t; _anexos.AddRange(a); Anexos(); _e.Avisar(x.Message); }
        _indo = false; Botao();
    }
}

/// <summary>Lista de modelos com busca, quanto pensar e o olho em quem entende imagem.</summary>
public static class EscolheModelo
{
    static readonly string[] Ordem = [.. Estado.Provedores.Keys];
    public static void Liga(Button b, Estado e, Func<string> le, Action<string> muda, Func<string>? modo = null, PlacementMode onde = PlacementMode.BottomEdgeAlignedLeft) => b.Solta(fl =>
    {
        var corpo = new StackPanel(); var busca = new TextBox { PlaceholderText = "Procurar modelo", MinHeight = 40 }; var esf = new StackPanel();
        void mostra()
        {
            var v = le(); var bs = v.Split('#')[0]; var at = e.AchaModelo(v); var q = (busca.Text ?? "").Trim(); esf.Children.Clear(); corpo.Children.Clear();
            if (at?.Esforcos.Length > 0 && q.Length == 0) { esf.Children.Add(U.T($"Quanto pensar em {at.Nome}", 12.5, "t3").Cabe(8, 10, 8, 6)); esf.Children.Add(U.Quebra(6, [.. at.Esforcos.Prepend("").Select(x => U.Bt(U.H(x.Length == 0 ? "Padrão" : Estado.Esforco.GetValueOrDefault(x, x), 13, FontWeight.Normal), () => { muda(x.Length == 0 ? bs : $"{bs}#{x}"); mostra(); }, "pil").Liga("aqui", (v.Contains('#') ? v.Split('#')[1] : "") == x))]).Cabe(6, 0, 6, 8)); esf.Children.Add(U.Traco()); }
            foreach (var g in e.Modelos.Where(m => $"{m.Nome} {m.Id} {Estado.Provedores.GetValueOrDefault(m.Provedor, m.Provedor)}".Contains(q, StringComparison.OrdinalIgnoreCase)).GroupBy(m => m.Provedor).OrderBy(g => Array.IndexOf(Ordem, g.Key) is var i && i < 0 ? 99 : i))
            {
                corpo.Children.Add(U.T(Estado.Provedores.GetValueOrDefault(g.Key, g.Key), 12.5, "t3").Cabe(10, 10, 10, 4));
                if (g.Key == "ollama" && modo?.Invoke() is { } mo && mo != "conversa") corpo.Children.Add(new Border { CornerRadius = new(10), Padding = new(10, 8), Margin = new(8, 0, 8, 6), Child = U.T("Em Pesquisa e Agente, estes modelos levam minutos para começar. Prefira um da nuvem.", 12.5, quebra: true) }.Cor(Border.BackgroundProperty, "solf"));
                foreach (var m in g.OrderBy(m => m.Nome, StringComparer.CurrentCultureIgnoreCase)) corpo.Children.Add(U.Bt(U.Gr("*,Auto,Auto", U.H(m.Nome, 14, m.Chave == bs ? FontWeight.SemiBold : FontWeight.Normal), m.Imagem ? U.Ic("eye", 15, "t3").Diz("Entende imagem") : new Panel(), m.Chave == bs ? U.Ic("check", 16).Cabe(8) : new Panel()), () => { muda(m.Chave); fl.Hide(); }, "item").Diz(m.Nome, false));
            }
            if (corpo.Children.Count == 0) corpo.Children.Add(U.T(e.Modelos.Count > 0 ? "Nenhum modelo com esse nome." : "Lendo os modelos.", 13.5, "t3").Cabe(12, 20, 12, 20));
        }
        busca.TextChanged += (_, _) => mostra(); mostra(); if (!e.Plataforma.Celular) busca.AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => busca.Focus());
        return new StackPanel { Width = 340, Children = { busca, esf, new ScrollViewer { Content = corpo, MaxHeight = 340, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled } } };
    }, onde);
}
