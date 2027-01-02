using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;

namespace Tino;

/// <summary>A moldura: menu, página aberta, criação ao lado, procura e recados. A mesma no computador e no celular.</summary>
public sealed class Casca : UserControl
{
    public static readonly (string Rota, string Nome, string Icone)[] Principal = [("meu", "Meu Tino", "circle-user-round"), ("plugins", "Plugins", "plug"), ("biblioteca", "Biblioteca", "images"), ("tarefas", "Central de tarefas", "alarm-clock"), ("inspiracao", "Inspiração", "lightbulb"), ("slides", "Slides", "presentation"), ("3d", "Tino 3D", "box")];
    public static readonly (string Rota, string Nome, string Icone)[] Resto = [("projetos", "Projetos", "folder-closed"), ("conversas", "Todas as conversas", "messages-square"), ("modelos", "Modelos e chaves", "cpu"), ("ajustes", "Ajustes", "settings")];
    readonly Estado _e; readonly Panel _raiz = new(); readonly Grid _corpo = new(); readonly Border _lado = new() { Width = 272, BorderThickness = new(0, 0, 1, 0) }, _veu = new(), _aviso; readonly ContentControl _pag = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch }; readonly TextBlock _avT; readonly Button _abre; readonly DispatcherTimer _some; readonly StackPanel _convs = new() { Spacing = 1 }, _nav = new() { Spacing = 1 }; readonly Panel _sobre = new(); readonly ContentControl _faixa = new();
    readonly List<string> _hist = []; List<string> _projs = []; string _rota = ""; bool _gaveta; PainelPrevia? _prev; Control? _dialogo;
    public bool Estreita { get; private set; } = true;
    public bool Larga { get; private set; }
    public Estado Estado => _e;
    public string Rota => _rota;
    public (string Versao, string Arquivo)? Nova { get; private set; }

    public Casca(Estado e)
    {
        _e = e; Focusable = true; _lado.Cor(Border.BackgroundProperty, "f1").Cor(Border.BorderBrushProperty, "linha"); _veu.Cor(Border.BackgroundProperty, "veu"); _veu.IsVisible = false; _veu.PointerPressed += (_, _) => Gaveta(false);
        _avT = U.T("", 14, "papel", quebra: true); _aviso = new Border { CornerRadius = new(14), Padding = new(18, 11), Margin = new(20, 0, 20, 92), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, MaxWidth = 560, Child = _avT, IsVisible = false }.Cor(Border.BackgroundProperty, "t1").Cor(Border.BoxShadowProperty, "sombra2");
        _some = new() { Interval = TimeSpan.FromSeconds(5) }; _some.Tick += (_, _) => { _some.Stop(); _aviso.IsVisible = !_e.Ligado; if (!_e.Ligado) _avT.Text = "Sem ligação com o motor. Tentando de novo."; };
        _abre = U.So("menu", "Abrir o menu", () => Gaveta(true), "b", 19).Com(b => { b.Width = b.Height = 40; b.Padding = default; b.Margin = new(10, 7, 0, 0); b.HorizontalAlignment = HorizontalAlignment.Left; b.VerticalAlignment = VerticalAlignment.Top; });
        _corpo.Children.Add(new Panel { Children = { _pag, _abre } }); _raiz.Children.AddRange([_corpo, _veu, _lado, _sobre, _aviso]); Content = _raiz; Lado();
        _e.Aviso += t => Dispatcher.UIThread.Post(() => { _avT.Text = t; _aviso.IsVisible = true; _some.Stop(); _some.Start(); }); _e.MudouLigacao += () => Dispatcher.UIThread.Post(() => { _some.Stop(); _avT.Text = "Sem ligação com o motor. Tentando de novo."; _aviso.IsVisible = !_e.Ligado; });
        _e.MudouSessoes += Menu; _e.MudouConta += Lado; _e.Saiu += Entrar; _e.Terminou += Acabou;
        SizeChanged += (_, a) => Mede(a.NewSize.Width); AddHandler(KeyDownEvent, Tecla, RoutingStrategies.Tunnel); Texto.Abre = u => _ = Fora(u);
        AttachedToVisualTree += (_, _) => { if (TopLevel.GetTopLevel(this) is not { } j) return; j.BackRequested += Volta; if (j.InsetsManager is { } i) { i.DisplayEdgeToEdgePreference = true; i.SafeAreaChanged += (_, _) => Folga(); } if (j.InputPane is { } p) p.StateChanged += (_, _) => Folga(); Folga(); };
        if (e.Motor.Passe is null) Entrar(); else { _ = e.Comeca(); Vai("novo"); } _ = Versoes();
    }
    /// <summary>Respeita o recorte da tela, a barra de baixo e o teclado do celular.</summary>
    void Folga() { var j = TopLevel.GetTopLevel(this); var s = j?.InsetsManager?.SafeAreaPadding ?? default; var t = j?.InputPane?.OccludedRect.Height ?? 0; _raiz.Margin = new(s.Left, s.Top, s.Right, Math.Max(s.Bottom, t)); }
    void Mede(double w) { Estreita = w < 900; Larga = w >= 1120; Arruma(); }
    void Arruma()
    {
        var fora = _rota.Length == 0; var fixo = !fora && !Estreita && _e.Ajustes.Menu; _lado.IsVisible = fixo || _gaveta; _lado.HorizontalAlignment = HorizontalAlignment.Left; _veu.IsVisible = _gaveta && !fixo; _abre.IsVisible = !fora && !fixo; _corpo.Margin = new(fixo ? 272 : 0, 0, 0, 0);
        _corpo.ColumnDefinitions = _prev is not null && Larga && !_prev.Cheio ? new("*,1.1*") : new("*"); if (_prev is null) return; Grid.SetColumn(_prev, Larga && !_prev.Cheio ? 1 : 0); _prev.Solta(Larga);
    }
    void Gaveta(bool v) { if (v && !Estreita) { _e.Ajustes.Menu = true; } else _gaveta = v; if (_prev is not null && Estreita && v) Fecha(); Arruma(); if (v) _ = LeProjetos(); }

    // ---------- caminhos ----------
    public void Novo() => Vai("novo");
    public void Vai(string rota) { Dialogo(null); if (rota == _rota) { Gaveta2(); return; } if (_rota.Length > 0) _hist.Add(_rota); if (_hist.Count > 60) _hist.RemoveAt(0); Abre(rota); }
    void Gaveta2() { _gaveta = false; Arruma(); }
    void Abre(string rota)
    {
        _rota = rota; _gaveta = false; Fecha(); var i = rota.IndexOf('/'); var (a, b) = i < 0 ? (rota, "") : (rota[..i], rota[(i + 1)..]);
        _pag.Content = a switch { "c" => _e.Sessoes?.FirstOrDefault(s => s.Id == b) is { } s ? new Conversa(_e, this, s) : Procura(b), "projetos" => b.Length > 0 ? Paginas.Projeto(this, b) : Paginas.Projetos(this), "conversas" => Paginas.Conversas(this), "biblioteca" => Paginas.Biblioteca(this), "tarefas" => Paginas.Tarefas(this), "modelos" => Paginas.Modelos(this), "plugins" => Paginas.Plugins(this), "meu" => Paginas.Meu(this), "inspiracao" => Paginas.Inspiracao(this), "slides" => Paginas.Oficina(this, "slides"), "3d" => Paginas.Oficina(this, "tresd"), "ajustes" => Paginas.Ajustes(this), _ => new Tino.Novo(_e, this) };
        Arruma(); Menu(); _ = LeProjetos(); if (_pag.Content is Control c && !_e.Plataforma.Celular && c is not Tino.Novo and not Conversa) Focus();
    }
    Control Procura(string id) { _ = _e.Faz(async () => { var j = await _e.Motor.Pede($"session/{id}"); if (_rota == "c/" + id) _pag.Content = new Conversa(_e, this, new(j!["data"]!)); }); return U.T("Abrindo a conversa", 14, "t3").Com(t => t.HorizontalAlignment = HorizontalAlignment.Center); }
    public void AbreNova(string modo, string texto) { Vai("novo"); if (_pag.Content is Tino.Novo n) n.Poe(modo, texto); }
    public void AbreSessao(Sessao s) { Vai("c/" + s.Id); if (_pag.Content is not Conversa c || c.Id != s.Id) _pag.Content = new Conversa(_e, this, s); }
    public void Conserta(string t) { if (_pag.Content is Conversa c) c.Manda(t); }
    public bool NaConversa => _pag.Content is Conversa;
    void Volta(object? _, RoutedEventArgs a) { if (Recua()) a.Handled = true; }
    /// <summary>O botão de voltar do Android e a tecla Esc fecham o que está por cima antes de trocar de página.</summary>
    public bool Recua(bool pagina = true)
    {
        if (_dialogo is not null) { Dialogo(null); return true; } if (_gaveta) { Gaveta(false); return true; } if (_prev is not null) { Fecha(); return true; }
        if (!pagina || _hist.Count == 0 || _rota.Length == 0) return false; var r = _hist[^1]; _hist.RemoveAt(_hist.Count - 1); Abre(r); return true;
    }
    void Tecla(object? _, KeyEventArgs a)
    {
        if (_rota.Length == 0) return; var c = (a.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0;
        if (a.Key == Key.Escape && Recua(false)) a.Handled = true; else if (c && a.Key == Key.K) { a.Handled = true; Procurar(); } else if (c && a.Key == Key.O && (a.KeyModifiers & KeyModifiers.Shift) != 0) { a.Handled = true; Vai("novo"); } else if (c && a.Key == Key.B) { a.Handled = true; _e.Ajustes.Menu = !_e.Ajustes.Menu; Arruma(); } else if (c && a.Key == Key.OemComma) { a.Handled = true; Vai("ajustes"); }
    }

    // ---------- menu ----------
    static string Tc(string k) => OperatingSystem.IsMacOS() ? "⌘" + k : "Ctrl " + k;
    public void Lado()
    {
        var topo = new Grid { Height = 54, Margin = new(12, 0), ColumnDefinitions = new("*,Auto"), Children = { U.Bt(U.Lin(10, new Olho(27), U.T("Tino", 20, peso: FontWeight.SemiBold)), () => Vai("novo")).Diz("Tino, começo", false).Com(b => { b.HorizontalAlignment = HorizontalAlignment.Left; b.Padding = new(5, 4); }), U.So("panel-left", "Esconder o menu", () => { if (_gaveta) Gaveta(false); else { _e.Ajustes.Menu = false; Arruma(); } }).Em(1) } };
        var nome = _e.Nome.Length > 0 ? _e.Nome : "Sua conta"; var conta = U.Bt(U.Gr("Auto,*,Auto", new Border { Width = 30, Height = 30, CornerRadius = new(15), Child = U.T(nome[..1].ToUpperInvariant(), 14, peso: FontWeight.SemiBold).Com(t => t.HorizontalAlignment = HorizontalAlignment.Center) }.Cor(Border.BackgroundProperty, "solf"), U.H(nome).Cabe(10), U.Ic("ellipsis", 17, "t3")), null, "item").Diz($"Conta de {nome}", false);
        conta.Solta(fl => U.Col(1, U.T(_e.Email, 12.5, "t3").Cabe(11, 7, 11, 7), U.Item("settings", "Ajustes", () => { fl.Hide(); Vai("ajustes"); }, Tc(",")), U.Item(Escuro ? "sun" : "moon", Escuro ? "Tema claro" : "Tema escuro", () => { fl.Hide(); _e.Ajustes.Tema = Escuro ? "claro" : "escuro"; App.Tema(_e.Ajustes.Tema); }), U.Item("external-link", "Abrir o site", () => { fl.Hide(); _ = Fora(_e.Motor.Base); }), U.Item("log-out", "Sair deste aparelho", () => { fl.Hide(); _ = _e.Sai(); })).Com(p => p.Width = 236), PlacementMode.TopEdgeAlignedLeft);
        _lado.Child = new Grid { RowDefinitions = new("Auto,Auto,*,Auto,Auto"), Children = { topo, new Border { Child = _nav.Com(n => (n.Parent as Border)?.Child = null), Margin = new(10, 0) }.Em(0, 1), U.Rola(new Border { Child = _convs.Com(n => (n.Parent as Border)?.Child = null), Padding = new(10, 0, 10, 14) }).Em(0, 2), _faixa.Com(f => (f.Parent as Grid)?.Children.Remove(f)).Em(0, 3), new Border { Padding = new(10), BorderThickness = new(0, 1, 0, 0), Child = conta }.Cor(Border.BorderBrushProperty, "linha").Em(0, 4) } }; Menu();
    }
    bool Escuro => ActualThemeVariant == ThemeVariant.Dark;
    string _marcaMenu = "";
    void Menu()
    {
        var l = _e.Sessoes ?? []; var marca = $"{_rota}|{string.Join(',', _projs)}|{string.Join('|', l.Select(s => s.Id + s.Titulo + s.Estrela + _e.Ativas.Contains(s.Id)))}|{_e.Sessoes is null}"; if (marca == _marcaMenu && _nav.Children.Count > 0) return; _marcaMenu = marca; _nav.Children.Clear(); _convs.Children.Clear();
        _nav.Children.Add(U.Item("message-circle-plus", "Nova conversa", () => Vai("novo"), _e.Plataforma.Celular ? null : Tc(OperatingSystem.IsMacOS() ? "⇧O" : "Shift O")).Liga("aqui", _rota == "novo").Cabe(0, 0, 0, 4)); _nav.Children.Add(U.Item("search", "Procurar", Procurar, _e.Plataforma.Celular ? null : Tc("K")));
        foreach (var (r, n, i) in Principal) _nav.Children.Add(U.Item(i, n, () => Vai(r)).Liga("aqui", _rota == r));
        var mais = U.Item("ellipsis", "Mais", () => { }); mais.Solta(fl => U.Col(1, [.. Resto.Select(x => U.Item(x.Icone, x.Nome, () => { fl.Hide(); Vai(x.Rota); }))]).Com(p => p.Width = 230)); _nav.Children.Add(mais);
        void tit(string t) => _convs.Children.Add(U.T(t, 12.5, "t3").Cabe(11, 16, 0, 5));
        tit("Espaço de trabalho"); _convs.Children.Add(U.Item("folder-plus", "Novo projeto", () => { Vai("projetos"); if (_pag.Content is Control c) Paginas.AbreForm(c); }, null, "fraco")); foreach (var p in _projs.Take(5)) _convs.Children.Add(U.Item("folder-closed", p.Replace('-', ' '), () => Vai("projetos/" + p), null, "fraco").Liga("aqui", _rota == "projetos/" + p)); if (_projs.Count > 5) _convs.Children.Add(U.Item("folder", $"Ver os {_projs.Count} projetos", () => Vai("projetos"), null, "fraco"));
        void lista(string t, IEnumerable<Sessao> q) { var ok = false; foreach (var s in q) { if (!ok) { tit(t); ok = true; } var b = U.Bt(U.Gr("*,Auto", U.H(s.Titulo, 14, FontWeight.Normal), _e.Ativas.Contains(s.Id) ? new Border { Width = 8, Height = 8, CornerRadius = new(4), VerticalAlignment = VerticalAlignment.Center }.Cor(Border.BackgroundProperty, "sol").Diz("Respondendo") : new Panel()), () => AbreSessao(s), "item", "fraco").Liga("aqui", _rota == "c/" + s.Id).Diz(s.Titulo, false); b.ContextFlyout = Opcoes(s); _convs.Children.Add(b); } }
        lista("Favoritas", l.Where(s => s.Estrela)); var hoje = DateTime.Today; foreach (var g in l.Where(s => !s.Estrela).Take(60).GroupBy(s => (hoje - s.Mexida.LocalDateTime.Date).Days switch { <= 0 => "Hoje", 1 => "Ontem", < 7 => "Últimos sete dias", < 31 => "Últimos trinta dias", _ => "Mais antigas" })) lista(g.Key, g);
        if (_e.Sessoes is { Count: 0 }) _convs.Children.Add(U.T("As conversas aparecem aqui.", 13.5, "t3").Cabe(11, 18));
    }
    public Flyout Opcoes(Sessao s)
    {
        var fl = new Flyout { FlyoutPresenterClasses = { "solto" } }; fl.Content = U.Col(1, U.Item("star", s.Estrela ? "Tirar dos favoritos" : "Favoritar", () => { fl.Hide(); _ = Estrela(s); }), U.Item("pencil", "Renomear", () => { fl.Hide(); Renomeia(s); }), U.Item("trash-2", "Apagar", () => { fl.Hide(); Pergunta($"Apagar \"{s.Titulo}\"?", "A conversa sai do servidor e não volta.", "Apagar", () => Apaga(s)); }, null, "perigo")).Com(p => p.Width = 210); return fl;
    }
    public Task Muda(Sessao s, JsonObject j) => _e.Faz(async () => { await _e.Motor.Pede($"session/{s.Id}", HttpMethod.Patch, j); await _e.LeSessoes(); });
    public Task Estrela(Sessao s) { var m = s.J["metadata"]?.DeepClone() as JsonObject ?? []; m["estrela"] = !s.Estrela; return Muda(s, new() { ["metadata"] = m }); }
    public Task Apaga(Sessao s) => _e.Faz(async () => { await _e.Motor.Pede($"session/{s.Id}", HttpMethod.Delete); _e.Guardado.Tira(s.Id); _hist.RemoveAll(h => h == "c/" + s.Id); await _e.LeSessoes(); if (_rota == "c/" + s.Id) Abre("novo"); });
    public void Renomeia(Sessao s) { var t = new TextBox { Text = s.Titulo, MaxLength = 120 }.Diz("Título", false); void vai() { var x = (t.Text ?? "").Trim(); Dialogo(null); if (x.Length > 0) _ = Muda(s, new() { ["title"] = x }); } t.KeyDown += (_, a) => { if (a.Key == Key.Enter) vai(); }; Dialogo(U.Col(14, U.T("Renomear a conversa", 18, peso: FontWeight.Medium), t, U.Lin(8, U.Bt("Guardar", vai, "b", "b1"), U.Bt("Cancelar", () => Dialogo(null), "b"))), 440); Dispatcher.UIThread.Post(() => { t.Focus(); t.SelectAll(); }, DispatcherPriority.Background); }
    public void Pergunta(string t, string sub, string sim, Func<Task> f) => Dialogo(U.Col(14, U.T(t, 18, peso: FontWeight.Medium, quebra: true), U.T(sub, 14.5, "t3", quebra: true), U.Lin(8, U.Bt(sim, () => { Dialogo(null); _ = f(); }, "b", "perigo"), U.Bt("Cancelar", () => Dialogo(null), "b"))), 440);
    public async Task<List<string>> LeProjetos() { if (_e.Motor.Passe is null) return _projs; try { _projs = [.. (await _e.Motor.Lista(Motor.Projetos)).Where(x => x.Pasta).Select(x => x.Nome)]; Menu(); } catch (Erro) { } return _projs; }

    // ---------- por cima de tudo ----------
    public void Dialogo(Control? c, double largura = 560, double topo = double.NaN)
    {
        _sobre.Children.Clear(); _dialogo = c; if (_prev is not null) _prev.Esconde(c is not null); if (c is null) return; var v = new Border().Cor(Border.BackgroundProperty, "veu"); v.PointerPressed += (_, _) => Dialogo(null);
        _sobre.Children.AddRange([v, new Border { MaxWidth = largura, Margin = new(16, double.IsNaN(topo) ? 16 : topo, 16, 16), Padding = new(double.IsNaN(topo) ? 22 : 0), CornerRadius = new(20), ClipToBounds = true, HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = double.IsNaN(topo) ? VerticalAlignment.Center : VerticalAlignment.Top, BorderThickness = new(1), Child = c }.Cl("entra").Cor(Border.BackgroundProperty, "papel").Cor(Border.BorderBrushProperty, "linha").Cor(Border.BoxShadowProperty, "sombra2")]);
    }
    public static string Liso(string x) => string.Concat(x.ToLowerInvariant().Normalize(NormalizationForm.FormD).Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark));
    public void Procurar()
    {
        var t = new TextBox { PlaceholderText = "Procurar conversa ou tela", MinHeight = 54, FontSize = 16, Padding = new(18, 14) }.Cl("nu").Diz("Procurar", false); var l = new StackPanel { Margin = new(6) }; var i = 0; List<(string Nome, string Sub, Action Vai)> op = [];
        void mostra() { var b = Liso((t.Text ?? "").Trim()); op = [.. new[] { ("novo", "Nova conversa", "") }.Concat(Principal).Concat(Resto).Select(x => (x.Item2, "Ir para", (Action)(() => Vai(x.Item1)))).Concat((_e.Sessoes ?? []).Select(s => (s.Titulo, U.Quando(s.Mexida), (Action)(() => AbreSessao(s))))).Where(x => Liso(x.Item1).Contains(b)).Take(40)]; i = Math.Clamp(i, 0, Math.Max(0, op.Count - 1)); l.Children.Clear(); for (var k = 0; k < op.Count; k++) { var o = op[k]; l.Children.Add(U.Bt(U.Gr("*,Auto", U.H(o.Nome, 14.5, FontWeight.Normal), U.T(o.Sub, 12.5, "t3")), () => { Dialogo(null); o.Vai(); }, "item").Liga("aqui", k == i).Diz(o.Nome, false)); } if (op.Count == 0) l.Children.Add(U.T("Nada com esse nome.", 14, "t3").Cabe(12, 26, 0, 26)); }
        t.TextChanged += (_, _) => { i = 0; mostra(); }; t.AddHandler(KeyDownEvent, (_, a) => { if (a.Key is Key.Down or Key.Up && op.Count > 0) { a.Handled = true; i = (i + (a.Key == Key.Down ? 1 : op.Count - 1)) % op.Count; for (var k = 0; k < l.Children.Count; k++) l.Children[k].Liga("aqui", k == i); l.Children[i].BringIntoView(); } else if (a.Key == Key.Enter && op.Count > 0) { a.Handled = true; var o = op[i]; Dialogo(null); o.Vai(); } }, RoutingStrategies.Tunnel); mostra();
        Gaveta2(); Dialogo(U.Col(0, t, U.Traco(), new ScrollViewer { Content = l, MaxHeight = 420, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }), 600, 70); Dispatcher.UIThread.Post(() => t.Focus(), DispatcherPriority.Background);
    }
    public void Previa(Criacao c) { Fecha(); _gaveta = false; _prev = new(this, c); _corpo.Children.Add(_prev); Arruma(); }
    public void Fecha() { if (_prev is null) return; _corpo.Children.Remove(_prev); _prev = null; Arruma(); }
    public void Arranja() => Arruma();

    // ---------- arquivos e sistema ----------
    public async Task Fora(string u) { if (Uri.TryCreate(u, UriKind.Absolute, out var x) && x.Scheme is "http" or "https" or "mailto" && TopLevel.GetTopLevel(this) is { } j && !await j.Launcher.LaunchUriAsync(x!)) _e.Avisar("Não consegui abrir o navegador."); }
    public async Task Copia(string t) { try { if (TopLevel.GetTopLevel(this)?.Clipboard is { } c) await c.SetTextAsync(t); } catch (Exception) { _e.Avisar("Não consegui copiar."); } }
    public async Task Salva(string nome, byte[] b)
    {
        if (TopLevel.GetTopLevel(this) is not { } j) return;
        try { var f = await j.StorageProvider.SaveFilePickerAsync(new() { SuggestedFileName = nome, DefaultExtension = System.IO.Path.GetExtension(nome).TrimStart('.') }); if (f is null) return; await using (var s = await f.OpenWriteAsync()) { if (s.CanSeek) s.SetLength(0); await s.WriteAsync(b); } _e.Avisar($"{f.Name} guardado."); } catch (Exception x) when (x is IOException or UnauthorizedAccessException) { _e.Avisar("Não consegui guardar nesse lugar."); }
    }
    public Task Baixa(string dir, string nome) => _e.Faz(async () => await Salva(nome.Split('/')[^1], await _e.Motor.Arquivo(dir, nome)));
    public Task AbreArquivo(string dir, string nome) => _e.Faz(async () =>
    {
        var ext = System.IO.Path.GetExtension(nome).TrimStart('.').ToLowerInvariant(); if (ext is "docx" or "xlsx" or "pptx" or "pdf" or "zip" or "sqlite" or "db" or "mp3" or "mp4") { await Baixa(dir, nome); return; }
        var b = await _e.Motor.Arquivo(dir, nome); if (ext is "png" or "jpg" or "jpeg" or "gif" or "webp") { Previa(new(ext, "", nome, b, (dir, nome))); return; }
        if (b.Take(4000).Contains((byte)0)) { await Salva(nome, b); return; } var t = Encoding.UTF8.GetString(b); Previa(new(ext, t.Length > 900_000 ? t[..900_000] : t, nome, null, (dir, nome)));
    });
    void Acabou(string id)
    {
        if (!_e.Ajustes.Avisos || _e.Sessoes?.FirstOrDefault(s => s.Id == id) is not { } s) return; var vendo = TopLevel.GetTopLevel(this) is not Window w || w.IsActive; if (vendo && _rota == "c/" + id) return; if (vendo) _e.Avisar($"{s.Titulo}: resposta pronta."); else _e.Plataforma.Avisa("Tino", $"{s.Titulo}: resposta pronta.");
    }
    async Task Versoes()
    {
        try { var v = await _e.Motor.Pede("versao", onde: "app"); if (Version.TryParse((string?)v?["versao"], out var n) && n > Version.Parse(Motor.Versao) && (v!["pacotes"] as JsonArray)?.FirstOrDefault(p => (string?)p!["alvo"] == _e.Plataforma.Alvo) is { } p) { Nova = (n.ToString(3), (string)p["arquivo"]!); _faixa.Content = U.BtIc("download", $"Baixar a versão {n.ToString(3)}", BaixaNova, "b", "b1").Com(b => { b.Margin = new(10, 0, 10, 10); b.HorizontalAlignment = HorizontalAlignment.Stretch; }); } } catch (Exception x) when (x is Erro or FormatException or System.Text.Json.JsonException) { }
    }
    public void BaixaNova() { if (Nova is { } n) _ = Fora($"{_e.Motor.Base}/baixar-app/{Uri.EscapeDataString(n.Arquivo)}"); }

    // ---------- entrar ----------
    CancellationTokenSource? _espera;
    void Entrar()
    {
        _espera?.Cancel(); _hist.Clear(); _rota = ""; _gaveta = false; Fecha(); Dialogo(null); _e.Para(); Arruma(); var b = U.Bt("Entrar pelo navegador", null, "b", "b1").Com(x => { x.Height = 46; x.Padding = new(22, 0); x.HorizontalAlignment = HorizontalAlignment.Center; }); b.Click += async (_, _) => { b.IsEnabled = false; await Pede(); b.IsEnabled = true; };
        Porta(U.T("Entre com a conta que você já usa no site. A senha e a segunda etapa ficam no navegador, e este aplicativo só recebe um passe, que dá para desligar quando quiser.", 15, "t3", quebra: true).Com(t => t.TextAlignment = TextAlignment.Center), b);
    }
    void Porta(params Control[] c) => _pag.Content = U.Rola(U.Col(20, [new Olho(104, true) { HorizontalAlignment = HorizontalAlignment.Center }, U.T("Converse com o Tino", 30, peso: FontWeight.Medium, quebra: true).Com(t => t.TextAlignment = TextAlignment.Center), .. c]).Com(p => { p.MaxWidth = 430; p.Margin = new(24, 60); p.VerticalAlignment = VerticalAlignment.Center; }));
    async Task Pede()
    {
        try
        {
            var r = await _e.Motor.Pede("pedir", j: new JsonObject { ["aparelho"] = _e.Plataforma.Aparelho }, onde: "app"); var cod = (string)r!["codigo"]!; var seg = (string)r["segredo"]!; var u = _e.Motor.Base + (string)r["caminho"]!; var ate = DateTime.UtcNow.AddSeconds((int?)r["segundos"] ?? 600); var c = _espera = new();
            Porta(U.T("Confira se o navegador mostra este código e toque em Permitir.", 15, "t3", quebra: true).Com(t => t.TextAlignment = TextAlignment.Center), new Border { Padding = new(0, 20), CornerRadius = new(18), Child = new SelectableTextBlock { Text = cod, FontSize = 32, LetterSpacing = 3, HorizontalAlignment = HorizontalAlignment.Center }.Cor(TextBlock.FontFamilyProperty, "Mono").Cor(TextBlock.ForegroundProperty, "t1") }.Cor(Border.BackgroundProperty, "f2"), U.Lin(8, U.Gira(), U.T("Esperando você permitir", 14, "t3")).Com(x => x.HorizontalAlignment = HorizontalAlignment.Center), U.Quebra(8, U.Bt("Abrir de novo", () => _ = Fora(u), "b"), U.Bt("Copiar o endereço", () => { _ = Copia(u); _e.Avisar("Endereço copiado."); }, "b"), U.Bt("Cancelar", Entrar, "b")).Com(x => x.HorizontalAlignment = HorizontalAlignment.Center));
            await Fora(u); var falhas = 0;
            while (!c.IsCancellationRequested && DateTime.UtcNow < ate)
            {
                await Task.Delay(2000, c.Token); JsonNode? p; try { p = await _e.Motor.Pede("pegar", j: new JsonObject { ["segredo"] = seg }, onde: "app", ct: c.Token); falhas = 0; } catch (Erro) when (++falhas < 20) { continue; }
                switch ((string?)p?["estado"]) { case "pronto": var passe = (string)p!["passe"]!; _e.Motor.Passe = passe; _e.Plataforma.GuardaPasse(passe); _hist.Clear(); (TopLevel.GetTopLevel(this) as Window)?.Activate(); Abre("novo"); _ = _e.Comeca(); return; case "recusado": Entrar(); _e.Avisar("O pedido foi recusado no navegador."); return; case "venceu": Entrar(); _e.Avisar("O código venceu. Peça outro."); return; }
            }
            if (!c.IsCancellationRequested) { Entrar(); _e.Avisar("O código venceu. Peça outro."); }
        }
        catch (OperationCanceledException) { }
        catch (Erro x) { Entrar(); _e.Avisar(x.Message); }
    }
}

/// <summary>Conversa nova: o boneco, a caixa, o projeto e as ideias de cada ferramenta.</summary>
public sealed class Novo : UserControl
{
    readonly Estado _e; readonly Casca _c; readonly Compositor _comp; readonly ContentControl _ideias = new(); readonly TextBlock _ola; readonly Button _proj; string _p = "";
    static readonly (string, string, string, string)[] Soltos = [("Página da web", "app", "Crie uma página da web completa sobre ___.", "globe"), ("Entender um código", "conversa", "Explique o que este código faz e aponte erros e riscos.\n\n```\n\n```", "code-xml"), ("Tabela comparativa", "pesquisa", "Compare ___ e ___ em uma tabela: preço, vantagens, limites e para quem serve. Cite as fontes.", "table-2")];
    public Novo(Estado e, Casca c)
    {
        _e = e; _c = c; _comp = new(e, "novo", e.Ajustes.Modelo, cima: false) { Envia = async (t, a) => c.AbreSessao(await e.Cria(t, a, _comp!.ModeloAtual, _comp.ModoAtual, _p.Length > 0 ? $"{Motor.Projetos}/{_p}" : null)), MudaModelo = v => e.Ajustes.Modelo = v, MudaModo = _ => Ideias() };
        _ola = U.T("", 31, peso: FontWeight.Medium, quebra: true).Com(t => t.TextAlignment = TextAlignment.Center); _proj = new Button { Height = 36, Padding = new(12, 0) }.Cl("fraco"); Proj(""); _proj.Solta(fl => { var p = new StackPanel { Width = 240 }; if (_p.Length > 0) p.Children.Add(U.Item("x", "Sem projeto", () => { fl.Hide(); Proj(""); })); void poe(List<string> l) { foreach (var x in l) p.Children.Add(U.Item("folder-closed", x.Replace('-', ' '), () => { fl.Hide(); Proj(x); })); p.Children.Add(U.Item("folder-plus", "Criar um projeto", () => { fl.Hide(); c.Vai("projetos"); }, null, "fraco")); } _ = Dispatcher.UIThread.InvokeAsync(async () => poe(await c.LeProjetos())); return p; });
        Content = U.Rola(U.Col(18, new Olho(92, true) { HorizontalAlignment = HorizontalAlignment.Center }, _ola, _comp.Cabe(0, 8), U.Lin(4, _proj, U.BtIc("plug", "Plugins", () => c.Vai("plugins"), "fraco").Com(b => { b.Height = 36; b.Padding = new(12, 0); })).Cabe(0, -8), _ideias).Com(p => { p.MaxWidth = 768; p.Margin = new(16, 64, 16, 30); p.VerticalAlignment = VerticalAlignment.Center; }));
        AttachedToVisualTree += (_, _) => { e.MudouConta += Conta; Conta(); }; DetachedFromVisualTree += (_, _) => e.MudouConta -= Conta;
    }
    void Proj(string p) { _p = p; _proj.Content = U.Lin(8, U.Ic("folder-closed", 16), U.H(p.Length > 0 ? p.Replace('-', ' ') : "Selecionar projeto", 14, FontWeight.Normal)); }
    void Conta() { var h = DateTime.Now.Hour; var n = _e.Nome.Split(' ')[0]; _ola.Text = $"{(h < 5 ? "Boa noite" : h < 12 ? "Bom dia" : h < 18 ? "Boa tarde" : "Boa noite")}{(n.Length > 0 ? $", {n}" : "")}"; Ideias(); }
    public void Poe(string modo, string texto) { _comp.PoeModo(modo); if (texto.Length > 0) _comp.Poe(texto); else _comp.Foca(); }
    void Ideias()
    {
        if (_comp is null) return; if (_e.Ferramenta(_comp.ModoAtual) is { } f) { _ideias.Content = U.Col(10, U.T(f.Curto, 13.5, "t3").Cabe(4), new Grade(300, 8, [.. f.Exemplos.Select(x => Paginas.Ideia(x.Nome, x.Texto, () => _comp.Poe(x.Texto)))])); return; }
        _ideias.Content = U.Quebra(8, [.. _e.Ferramentas.Select(x => U.BtIc(Compositor.IcFerr(x.Icone), x.Nome, () => { _comp.PoeModo(x.Id); _comp.Foca(); }, "ficha")), .. Soltos.Select(x => U.BtIc(x.Item4, x.Item1, () => Poe(x.Item2, x.Item3), "ficha"))]);
    }
}

/// <summary>Cartões lado a lado, tantos quantos cabem, todos da mesma altura em cada linha.</summary>
public sealed class Grade : Panel
{
    readonly double _min, _vao;
    public Grade(double min, double vao, params Control[] f) { _min = min; _vao = vao; Children.AddRange(f); }
    (int, double) Conta(double w) { if (double.IsInfinity(w)) w = _min * 3; var n = Math.Max(1, (int)((w + _vao) / (_min + _vao))); return (n, (w - _vao * (n - 1)) / n); }
    protected override Size MeasureOverride(Size s) { var (n, w) = Conta(s.Width); double h = 0; var c = Children.Where(x => x.IsVisible).ToList(); for (var i = 0; i < c.Count; i += n) { double m = 0; for (var k = i; k < Math.Min(c.Count, i + n); k++) { c[k].Measure(new(w, double.PositiveInfinity)); m = Math.Max(m, c[k].DesiredSize.Height); } h += m + (i > 0 ? _vao : 0); } return new(double.IsInfinity(s.Width) ? w * n : s.Width, h); }
    protected override Size ArrangeOverride(Size s) { var (n, w) = Conta(s.Width); double y = 0; var t = Children.Where(x => x.IsVisible).ToList(); for (var i = 0; i < t.Count; i += n) { var l = t.Skip(i).Take(n).ToList(); var m = l.Max(c => c.DesiredSize.Height); for (var k = 0; k < l.Count; k++) l[k].Arrange(new(k * (w + _vao), y, w, m)); y += m + _vao; } return s; }
}
