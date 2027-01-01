using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;

namespace Tino;

public sealed class Conversa : UserControl
{
    static readonly Dictionary<string, (string, string)> Ferr = new()
    {
        ["read"] = ("Lendo", "Leu"), ["edit"] = ("Editando", "Editou"), ["write"] = ("Escrevendo", "Escreveu"), ["patch"] = ("Alterando", "Alterou"), ["apply_patch"] = ("Alterando", "Alterou"), ["shell"] = ("Rodando", "Rodou"), ["bash"] = ("Rodando", "Rodou"), ["grep"] = ("Procurando", "Procurou"), ["glob"] = ("Listando", "Listou"), ["webfetch"] = ("Abrindo", "Abriu"), ["websearch"] = ("Pesquisando", "Pesquisou"), ["todowrite"] = ("Planejando", "Planejou"), ["subagent"] = ("Chamando ajuda", "Chamou ajuda"), ["execute"] = ("Executando", "Executou"),
        ["aft-docs_buscar_docs"] = ("Procurando nos documentos da Aft", "Procurou nos documentos da Aft"), ["aft-docs_ler_pagina"] = ("Lendo a página da Aft", "Leu a página da Aft"), ["aft-docs_sintaxe"] = ("Lendo a sintaxe da Aft", "Leu a sintaxe da Aft"), ["aft-docs_exemplos"] = ("Vendo exemplos", "Viu exemplos"), ["aft-docs_verificar"] = ("Conferindo o código Aft", "Conferiu o código Aft"), ["aft-docs_explicar_erro"] = ("Lendo sobre o erro", "Leu sobre o erro"), ["aft-docs_modulo"] = ("Lendo o módulo", "Leu o módulo"), ["aft-docs_comando"] = ("Lendo o comando", "Leu o comando"), ["aft-docs_visao_geral"] = ("Abrindo os documentos da Aft", "Abriu os documentos da Aft"),
    };
    readonly Estado _e; readonly Casca _c; readonly StackPanel _l = new() { Spacing = 26, MaxWidth = 740, Margin = new(20, 12, 20, 40) }; readonly StackPanel _vivo = new() { Spacing = 10 }, _topo = new() { Orientation = Orientation.Horizontal, Spacing = 2, VerticalAlignment = VerticalAlignment.Center }; readonly ScrollViewer _r; readonly TextBlock _tit; readonly Button _fim; readonly Olho _olho = new(42, true); readonly ContentControl _pensaC = new(), _aoC = new(); readonly StackPanel _permC = new() { Spacing = 10 }; readonly TextBlock _esp;
    readonly Compositor _comp; readonly Dictionary<string, (string Marca, Control C)> _feitos = []; readonly DispatcherTimer _logo, _pinta, _batida;
    Sessao _s; List<JsonNode> _m = []; bool _viva, _segue = true, _acabou, _lido; string _ao = "", _pensa = "", _fala = "", _edita = "", _abriu = ""; List<JsonNode> _perms = []; readonly HashSet<string> _abertos = [];
    public string Id => _s.Id;

    public Conversa(Estado e, Casca c, Sessao s)
    {
        _e = e; _c = c; _s = s; _tit = U.T(s.Titulo, 15, peso: FontWeight.Medium); _esp = U.T("Um instante", 14.5, "t3");
        _vivo.Children.AddRange([_olho.Com(o => o.HorizontalAlignment = HorizontalAlignment.Left), _pensaC, _aoC, _esp, _permC]); _vivo.IsVisible = false;
        _r = U.Rola(_l); _fim = U.Bt(U.Ic("arrow-down", 17), () => { _segue = true; _r.ScrollToEnd(); }, "b").Com(b => { b.Width = b.Height = 36; b.Padding = default; b.CornerRadius = new(18); b.HorizontalAlignment = HorizontalAlignment.Center; b.VerticalAlignment = VerticalAlignment.Bottom; b.Margin = new(0, 0, 0, 10); b.IsVisible = false; }).Diz("Ir para o fim");
        _r.ScrollChanged += (_, a) => { if (a.ExtentDelta.Y != 0 && _segue) { _r.ScrollToEnd(); return; } var d = _r.Extent.Height - _r.Viewport.Height - _r.Offset.Y; if (a.OffsetDelta.Y != 0) _segue = d < 90; _fim.IsVisible = d > 340; };
        _comp = new(e, s.Id, s.Modelo.Length > 0 ? s.Modelo : e.Ajustes.Modelo, Estado.Modos.Any(m => m.Id == s.Agente) || e.Ferramenta(s.Agente) is not null ? s.Agente : "conversa") { Envia = Enviar, Dica = "Responda ao Tino", Parar = () => _ = Faz(() => e.Motor.Pede($"session/{Id}/interrupt", HttpMethod.Post)), MudaModelo = v => { e.Ajustes.Modelo = v; _ = Faz(() => e.Motor.Pede($"session/{Id}/model", j: new JsonObject { ["model"] = Estado.Ref(v) })); }, MudaModo = m => _ = Faz(() => e.Motor.Pede($"session/{Id}/agent", j: new JsonObject { ["agent"] = m })) };
        Topo();
        var baixo = new StackPanel { MaxWidth = 772, Margin = new(14, 0, 14, 8), Spacing = 6, Children = { _comp, U.T("O Tino erra. Confira o que for importante.", 12, "t3").Com(t => t.HorizontalAlignment = HorizontalAlignment.Center) } };
        Content = new Grid { RowDefinitions = new("Auto,*,Auto"), Children = { new Grid { Height = 54, Margin = new(c.Estreita ? 58 : 20, 0, 10, 0), ColumnDefinitions = new("*,Auto"), Children = { _tit, _topo.Em(1) } }, new Panel { Children = { _r, _fim } }.Em(0, 1), baixo.Em(0, 2) } };
        _logo = new() { Interval = TimeSpan.FromMilliseconds(140) }; _logo.Tick += (_, _) => { _logo.Stop(); _ = Ler(); };
        _pinta = new() { Interval = TimeSpan.FromMilliseconds(90) }; _pinta.Tick += (_, _) => { _pinta.Stop(); Vivo(); };
        _batida = new() { Interval = TimeSpan.FromSeconds(6) }; _batida.Tick += (_, _) => { if (_viva) _ = Ler(); };
        AttachedToVisualTree += (_, _) => { _e.Evento += Ouve; _batida.Start(); if (!_lido && e.Guardado.Le(Id) is JsonArray g) { _m = [.. g.Select(x => x!)]; Mostra(); } _ = Ler(); };
        DetachedFromVisualTree += (_, _) => { _e.Evento -= Ouve; _batida.Stop(); _logo.Stop(); _e.Plataforma.Cala(); };
    }

    Task Faz(Func<Task> f) => _e.Faz(async () => { await f(); await Ler(true); });
    void Topo()
    {
        _topo.Children.Clear(); _tit.Text = _s.Titulo;
        _topo.Children.Add(U.Bt(U.Ic("star", 17, _s.Estrela ? "sol" : null, _s.Estrela), () => _ = Faz(async () => { var m = _s.J["metadata"]?.DeepClone() as JsonObject ?? []; m["estrela"] = !_s.Estrela; await _e.Motor.Pede($"session/{Id}", HttpMethod.Patch, new JsonObject { ["metadata"] = m }); await _e.LeSessoes(); }), "ic").Diz(_s.Estrela ? "Tirar dos favoritos" : "Favoritar"));
        _topo.Children.Add(U.So("save", "Salvar a conversa em Markdown", () => _ = _c.Salva($"{Estado.Slug(_s.Titulo)}.md", Encoding.UTF8.GetBytes(Tudo()))));
        _topo.Children.Add(U.Apagar("a conversa", () => _ = _e.Faz(async () => { await _e.Motor.Pede($"session/{Id}", HttpMethod.Delete); _e.Guardado.Tira(Id); await _e.LeSessoes(); _c.Novo(); })));
    }
    string Tudo() { var b = new StringBuilder($"# {_s.Titulo}\n"); foreach (var m in _m) { var k = (string?)m["type"]; if (k == "user") b.Append($"\n## Você\n\n{TxP(m)}\n"); else if (k == "assistant") b.Append($"\n## Tino\n\n{TxR(m)}\n"); } return b.ToString(); }
    static string TxP(JsonNode m) => (string?)m["text"] ?? (string?)m["payload"]?["text"] ?? "";
    static string TxR(JsonNode m) => string.Join("\n\n", (m["content"] as JsonArray ?? []).Where(p => (string?)p!["type"] == "text").Select(p => (string?)p!["text"] ?? "")).Trim();

    void Ouve(JsonNode e) => Dispatcher.UIThread.Post(() =>
    {
        var t = (string?)e["type"] ?? ""; if (t == "tino.voltou") { _ = Ler(); return; } if ((string?)e["data"]?["sessionID"] != Id) return;
        if (t is "session.text.delta" or "session.reasoning.delta") { var d = (string?)e["data"]?["delta"] ?? ""; if (t == "session.text.delta") _ao += d; else _pensa += d; if (!_viva) { _viva = true; _comp.Viva(true, "Escreva um complemento"); } if (!_pinta.IsEnabled) _pinta.Start(); return; }
        if (t.EndsWith(".delta")) return;
        if (Regex.IsMatch(t, @"^session\.(text|step|tool\w*)\.(ended|completed|called|finished)|^session\.execution\.(succeeded|failed|interrupted|ended|completed)")) _acabou = true;
        _logo.Stop(); _logo.Start();
    });

    bool _lendo, _denovo;
    public async Task Ler(bool agora = false)
    {
        if (_lendo) { _denovo = true; return; } _lendo = true;
        try
        {
            var a = _e.Motor.Pede($"session/{Id}/message?limit=100&order=desc"); var b = _e.Motor.Pede($"session/{Id}"); var c = _e.Motor.Pede("session/active"); var d = _e.Motor.Pede($"session/{Id}/permission"); await Task.WhenAll(a, b, c, d);
            var l = (a.Result?["data"] as JsonArray ?? []).Select(x => x!.DeepClone()).Reverse().ToList(); var anda = c.Result?["data"]?[Id] is not null; var era = _viva; _m = l; _s = new(b.Result!["data"]!); _perms = [.. (d.Result?["data"] as JsonArray ?? []).Select(x => x!)]; _viva = anda; _lido = true;
            if (_acabou || !anda) { _acabou = false; _ao = ""; _pensa = ""; }
            _comp.Viva(anda, anda ? "Escreva um complemento" : "Responda ao Tino"); Topo(); Mostra(); if (!anda) { _e.Guardado.Poe(Id, new JsonArray([.. l.TakeLast(60).Select(x => x.DeepClone())])); _ = Arquivos(); }
            // terminou agora: abre ao lado a página que o modelo acabou de criar
            if (era && !anda && _c.Larga && l.LastOrDefault(m => (string?)m["type"] == "assistant") is { } u && (string)u["id"]! != _abriu && Md.Acha(TxR(u)) is { } cr) { _abriu = (string)u["id"]!; _c.Previa(cr); }
        }
        catch (Erro x) { if (x.Codigo != 401 && (_e.Ligado || _m.Count == 0)) _e.Avisar(x.Message); Mostra(); }
        finally { _lendo = false; }
        if (_denovo) { _denovo = false; await Ler(); }
    }

    async Task Enviar(string t, List<Anexo> a)
    {
        _segue = true; _viva = true; _comp.Viva(true); Vivo();
        try { if (_s.Agente == "conversa" && Estado.FalaDeAft(t)) await _e.Motor.Pede($"session/{Id}/agent", j: new JsonObject { ["agent"] = "aftdoc" }); await _e.Manda(Id, t, a); await Ler(); } catch (Erro) { _viva = false; _comp.Viva(false); Vivo(); throw; }
    }
    public void Manda(string t) => _ = _e.Faz(() => Enviar(t, []));
    Task Refaz(JsonNode m, string t) => Faz(async () =>
    {
        _segue = true; _edita = ""; var id = (string)m["id"]!; var a = (m["files"] as JsonArray ?? []).Where(f => ((string?)f!["uri"])?.StartsWith("data:") == true).Select(f => new Anexo((string?)f!["name"] ?? "anexo", (string)f["uri"]!, 0, "texto")).ToList();
        await _e.Motor.Pede($"session/{Id}/revert/stage", j: new JsonObject { ["messageID"] = id, ["files"] = true }); await _e.Motor.Pede($"session/{Id}/revert/commit", HttpMethod.Post); _viva = true; await _e.Manda(Id, t, a);
    });

    // ---------- desenho ----------
    void Mostra()
    {
        var vis = _m.Where(m => (string?)m["type"] is "user" or "assistant" or "compaction").ToList(); var ur = vis.LastOrDefault(m => (string?)m["type"] == "assistant"); var novos = new List<Control>();
        if (vis.Count == 0) novos.Add(_lido ? U.T("Mande a primeira mensagem.", 14, "t3") : U.Lin(8, U.Gira(), U.T("Abrindo a conversa", 14, "t3")).Cabe(0, 30));
        foreach (var m in vis)
        {
            var id = (string)m["id"]!; var marca = $"{m.ToJsonString().GetHashCode()}|{m == ur}|{_viva}|{_edita == id}|{_fala == id}|{_e.Ajustes.Letra}|{_e.Modelos.Count}";
            if (!_feitos.TryGetValue(id, out var f) || f.Marca != marca) _feitos[id] = f = (marca, (string?)m["type"] switch { "user" => Minha(m), "assistant" => Dele(m, m == ur, vis), _ => U.T("O começo da conversa foi resumido para caber no modelo.", 13, "t3").Com(t => t.HorizontalAlignment = HorizontalAlignment.Center) });
            novos.Add(f.C);
        }
        novos.Add(_vivo); if (_arqs is not null) novos.Add(_arqs);
        if (!novos.SequenceEqual(_l.Children)) { for (var i = 0; i < novos.Count; i++) { if (i < _l.Children.Count && ReferenceEquals(_l.Children[i], novos[i])) continue; _l.Children.Remove(novos[i]); _l.Children.Insert(Math.Min(i, _l.Children.Count), novos[i]); } while (_l.Children.Count > novos.Count) _l.Children.RemoveAt(_l.Children.Count - 1); }
        foreach (var k in _feitos.Keys.Except(vis.Select(m => (string)m["id"]!)).ToList()) _feitos.Remove(k); Vivo();
    }
    void Vivo()
    {
        var ult = _m.LastOrDefault(m => (string?)m["type"] is "user" or "assistant"); var fer = (string?)ult?["type"] == "assistant" ? (ult["content"] as JsonArray)?.LastOrDefault(p => (string?)p!["type"] == "tool" && (string?)p["state"]?["status"] is not ("completed" or "error" or "failed")) : null; var n = (string?)fer?["name"] ?? "";
        _olho.Estado = _perms.Count > 0 ? "espera" : n.Length > 0 ? Regex.IsMatch(n, "web|buscar_") ? "procura" : Regex.IsMatch(n, "read|grep|glob|aft-docs") ? "le" : "roda" : _ao.Length > 0 ? "escreve" : "pensa";
        _vivo.IsVisible = _viva || _ao.Length > 0 || _perms.Count > 0; _esp.IsVisible = _ao.Length == 0 && _pensa.Length == 0 && _perms.Count == 0; _esp.Text = _s.Modelo.StartsWith("ollama/") ? "Lendo a mensagem no servidor. A primeira resposta demora mais." : "Um instante";
        _pensaC.Content = _pensa.Length > 0 ? Pensou("vivo", _pensa, _ao.Length == 0 ? "Pensando" : "Pensou") : null; _aoC.Content = _ao.Length > 0 ? Md.Faz(_ao, _e.Ajustes.Letra, _c.Previa) : null;
        var ids = string.Join(',', _perms.Select(p => (string?)p["id"])); if ((string?)_permC.Tag != ids) { _permC.Tag = ids; _permC.Children.Clear(); foreach (var p in _perms) _permC.Children.Add(Permissao(p)); }
    }
    Control Dobra(string chave, Control cab, Func<Control> dentro, bool caixa)
    {
        var d = new ContentControl(); var seta = new ContentControl(); var b = new Button { HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = caixa ? HorizontalAlignment.Stretch : HorizontalAlignment.Left, Padding = caixa ? new(12, 9) : new(0, 2), Content = U.Gr(caixa ? "*,Auto" : "Auto,Auto", cab, seta.Cabe(6)) };
        void poe() { var a = _abertos.Contains(chave); seta.Content = U.Ic(a ? "chevron-down" : "chevron-right", 15, "t3"); d.Content = a ? dentro() : null; } b.Click += (_, _) => { if (!_abertos.Remove(chave)) _abertos.Add(chave); poe(); }; poe(); var p = U.Col(0, b, d);
        return caixa ? new Border { Child = p, CornerRadius = new(12), BorderThickness = new(1), ClipToBounds = true }.Cor(Border.BackgroundProperty, "papel").Cor(Border.BorderBrushProperty, "linha") : p;
    }
    Control Pensou(string k, string t, string rotulo) => Dobra("p:" + k, U.T(rotulo, 14, "t3"), () => new Border { BorderThickness = new(2, 0, 0, 0), Padding = new(14, 0, 0, 0), Margin = new(0, 6, 0, 0), Child = new Texto { Inlines = null, Text = t.Trim(), FontSize = 14, LineHeight = 21 }.Cor(TextBlock.ForegroundProperty, "t3") }.Cor(Border.BorderBrushProperty, "linha"), false);
    Control Passo(JsonNode p, string k)
    {
        var s = p["state"]; var st = (string?)s?["status"] ?? ""; var mau = st is "error" or "failed"; var fim = mau || st == "completed"; var nome = (string?)p["name"] ?? ""; var (a, b) = Ferr.GetValueOrDefault(nome, (nome, nome)); var i = s?["input"];
        string alvo = ""; if (i is JsonValue v && v.TryGetValue<string>(out var q)) alvo = q; else if (i is JsonObject o) foreach (var c in new[] { "query", "url", "command", "path", "filePath", "pattern", "description", "name", "consulta", "rota", "nome", "termo", "assunto" }) if (o[c] is JsonValue w && w.TryGetValue<string>(out var z)) { alvo = z.Replace(_s.Dir + "/", ""); break; }
        var saida = mau ? (s?["error"] is JsonValue e1 ? (string?)e1 : (string?)s?["error"]?["message"]) ?? "" : string.Join("\n", (s?["content"] as JsonArray ?? []).Select(c => (string?)c!["text"] ?? ""));
        return Dobra("f:" + k, U.Gr("Auto,Auto,*", fim ? U.Ic(mau ? "x" : "check", 15, mau ? "alerta" : "t3") : U.Gira(15), U.T(fim ? b : a, 13.5).Cabe(10, 0, 8), U.T(alvo.ReplaceLineEndings(" "), 13.5, "t3")), () => new Border { BorderThickness = new(0, 1, 0, 0), Child = new ScrollViewer { MaxHeight = 320, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Content = new Texto { Inlines = null, Text = saida.Length > 0 ? saida[..Math.Min(12000, saida.Length)] : fim ? "Sem saída." : "Trabalhando.", FontSize = 12.5, LineHeight = 20, Margin = new(12) }.Cor(TextBlock.FontFamilyProperty, "Mono").Cor(TextBlock.ForegroundProperty, "t2") } }.Cor(Border.BorderBrushProperty, "linha"), true);
    }
    Control Permissao(JsonNode p)
    {
        var ac = (string?)p["action"] ?? ""; var oque = ac switch { "shell" => "rodar este comando", "edit" => "editar este arquivo", "read" => "ler este arquivo", "external_directory" => "sair da pasta", _ => $"usar {ac}" };
        var bs = U.Lin(8); foreach (var (n, d, c) in new[] { ("Permitir", "once", "b1"), ("Sempre", "always", ""), ("Não", "reject", "") }) bs.Children.Add(U.Bt(n, () => { bs.IsEnabled = false; _ = _e.Faz(async () => { try { await _e.Motor.Pede($"session/{Id}/permission/{p["id"]}/reply", j: new JsonObject { ["decision"] = d }); } finally { bs.IsEnabled = true; } _logo.Start(); }); }, c.Length > 0 ? ["b", c] : ["b"]));
        return new Border { CornerRadius = new(16), BorderThickness = new(2), Padding = new(16), Child = U.Col(12, U.T($"Posso {oque}?", 15, peso: FontWeight.SemiBold), new Border { CornerRadius = new(10), Padding = new(12), MaxHeight = 170, Child = U.Rola(new Texto { Inlines = null, Text = string.Join("\n", (p["resources"] as JsonArray ?? []).Select(x => (string?)x)), FontSize = 12.5 }.Cor(TextBlock.FontFamilyProperty, "Mono")) }.Cor(Border.BackgroundProperty, "f2"), bs) }.Cor(Border.BorderBrushProperty, "sol");
    }
    Control Minha(JsonNode m)
    {
        var id = (string)m["id"]!; var tx = TxP(m);
        if (_edita == id)
        {
            var t = new TextBox { Text = tx, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MaxHeight = 320, FontSize = 16 }.Cl("nu"); t.AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => t.Focus());
            return new Border { Padding = new(8), Child = U.Col(8, t, U.T("O que veio depois desta mensagem será refeito.", 12.5, "t3", quebra: true).Cabe(14), U.Lin(8, U.Bt("Cancelar", () => { _edita = ""; Mostra(); }, "b"), U.Bt("Enviar", () => { if (!string.IsNullOrWhiteSpace(t.Text)) _ = Refaz(m, t.Text); }, "b", "b1")).Com(x => x.HorizontalAlignment = HorizontalAlignment.Right)) }.Cl("caixa");
        }
        var p = new StackPanel { Spacing = 5, HorizontalAlignment = HorizontalAlignment.Right, Margin = new(_c.Estreita ? 30 : 90, 0, 0, 0) };
        foreach (var f in m["files"] as JsonArray ?? []) { var u = (string?)f!["uri"] ?? ""; var n = (string?)f["name"] ?? "anexo"; p.Children.Add(new Border { CornerRadius = new(12), BorderThickness = new(1), Padding = new(10, 7), HorizontalAlignment = HorizontalAlignment.Right, Child = u.StartsWith("data:image/") && Compositor.Foto(u, 480) is { } b ? new Image { Source = b, MaxHeight = 170, MaxWidth = 260 } : U.Lin(8, U.Ic("file-text", 16, "t3"), U.T(n, 13)) }.Cor(Border.BorderBrushProperty, "linha")); }
        p.Children.Add(new Border { CornerRadius = new(20, 20, 6, 20), Padding = new(16, 10), HorizontalAlignment = HorizontalAlignment.Right, Child = new Texto { Inlines = null, Text = tx, FontSize = 16 * _e.Ajustes.Letra, LineHeight = Math.Round(25 * _e.Ajustes.Letra) } }.Cor(Border.BackgroundProperty, "f2"));
        p.Children.Add(U.Lin(0, Copia(tx), U.So("pencil", "Editar", () => { _edita = id; Mostra(); }, "mi", 15).Com(b => b.IsEnabled = !_viva)).Com(x => x.HorizontalAlignment = HorizontalAlignment.Right)); return p;
    }
    Button Copia(string t) { var b = U.So("copy", "Copiar", null, "mi", 15); b.Click += async (_, _) => { await _c.Copia(t); b.Content = U.Ic("check", 15); await Task.Delay(1500); b.Content = U.Ic("copy", 15); }; return b; }
    Control Dele(JsonNode m, bool ultima, List<JsonNode> vis)
    {
        var id = (string)m["id"]!; var p = new StackPanel { Spacing = 11 }; var i = 0; var fim = (double?)m["time"]?["completed"]; var seg = fim is null ? 0 : Math.Max(1, (int)Math.Round((fim.Value - ((double?)m["time"]?["created"] ?? fim.Value)) / 1000)); var partes = m["content"] as JsonArray ?? [];
        foreach (var x in partes) { var k = $"{id}:{i++}"; var tx = (string?)x!["text"] ?? ""; switch ((string?)x["type"]) { case "text" when tx.Length > 0 && (fim is not null || _ao.Length == 0 || x != partes[^1]): p.Children.Add(Md.Faz(tx, _e.Ajustes.Letra, _c.Previa, t => _ = _c.Copia(t))); break; case "reasoning" when tx.Length > 0 && (fim is not null || _pensa.Length == 0): p.Children.Add(Pensou(k, tx, partes.Count == 1 && seg > 0 ? $"Pensou por {seg} s" : "Pensou")); break; case "tool": p.Children.Add(Passo(x, k)); break; } }
        if ((string?)m["error"]?["message"] is { } er) p.Children.Add(new Border { CornerRadius = new(12), Padding = new(16, 12), Child = U.T(Regex.IsMatch(er, "rate|limit|429|quota", RegexOptions.IgnoreCase) ? "Este provedor recusou por limite de uso. Troque de modelo ou espere um pouco." : er, 14, "alerta", quebra: true) }.Cor(Border.BackgroundProperty, "alertaf"));
        var t2 = TxR(m); if (fim is not null && t2.Length > 0)
        {
            var meu = vis.Take(vis.IndexOf(m)).LastOrDefault(x => (string?)x["type"] == "user"); var mo = m["model"] is { } md ? $"{md["providerID"]}/{md["id"]}" : "";
            p.Children.Add(U.Lin(0, Copia(t2), U.So(_fala == id ? "volume-x" : "volume-2", _fala == id ? "Parar de ler" : "Ler em voz alta", () => { _e.Plataforma.Cala(); if (_fala == id) { _fala = ""; Mostra(); return; } _fala = id; Mostra(); _e.Plataforma.Fala(Falavel(t2), () => Dispatcher.UIThread.Post(() => { if (_fala == id) { _fala = ""; Mostra(); } })); }, "mi", 15), ultima && meu is not null ? U.So("refresh-cw", "Responder de novo", () => _ = Refaz(meu, TxP(meu)), "mi", 15).Com(b => b.IsEnabled = !_viva) : null, U.T($"{_e.NomeModelo(mo)}, {seg} s", 12.5, "t3").Cabe(6)));
        }
        return p;
    }
    public static string Falavel(string t) => Regex.Replace(Regex.Replace(Regex.Replace(t, @"```[\s\S]*?(```|$)", " Trecho de código. "), @"\]\([^)]*\)", "]"), @"[*_#`>|\[\]]", "");

    Control? _arqs;
    async Task Arquivos()
    {
        if (_s.Dir == Motor.Raiz) return; var l = (await _e.Motor.Lista(_s.Dir)).Where(x => !x.Pasta && !x.Nome.StartsWith('.') && x.Nome != "AGENTS.md").Take(40).ToList(); _arqs = l.Count == 0 ? null : U.Col(8, U.Lin(8, U.Ic("folder", 16, "t3"), U.T("Arquivos desta conversa", 13.5, "t3")), U.Quebra(8, [.. l.Select(x => U.BtIc("file-text", x.Nome, () => _ = _c.AbreArquivo(_s.Dir, x.Nome), "b"))])); Mostra();
    }
}
