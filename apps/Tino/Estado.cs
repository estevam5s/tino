using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Avalonia.Threading;

namespace Tino;

public sealed record Ferramenta(string Id, string Nome, string Curto, string Dica, string Icone, bool Maquina, (string Nome, string Texto)[] Exemplos);
public sealed record PedidoPronto(string Nome, string Titulo, string Texto, string? Modo);
public sealed record Anexo(string Nome, string Uri, long Tam, string Tipo);

public sealed class Sessao(JsonNode j)
{
    public JsonNode J => j;
    public string Id => (string)j["id"]!;
    public string Titulo => (string?)j["title"] is { Length: > 0 } t ? t : "Conversa";
    public string Agente => (string?)j["agent"] ?? "conversa";
    public string Dir => (string?)j["location"]?["directory"] ?? Motor.Raiz;
    public bool Filha => j["parentID"] is not null;
    public bool Arquivada => j["time"]?["archived"] is not null;
    public DateTimeOffset Mexida => DateTimeOffset.FromUnixTimeMilliseconds((long?)(double?)j["time"]?["updated"] ?? 0);
    public bool Estrela => (bool?)j["metadata"]?["estrela"] == true;
    public string Modelo => j["model"] is { } m ? $"{m["providerID"]}/{m["id"]}{((string?)m["variant"] is { } v && v != "default" ? "#" + v : "")}" : "";
}

public sealed class Modelo(JsonNode j)
{
    public string Id => (string)j["id"]!;
    public string Provedor => (string)j["providerID"]!;
    public string Chave => $"{Provedor}/{Id}";
    public string Nome => Provedor == "ollama" ? Id : Regex.Replace((string?)j["name"] ?? Id, @"\s*\(free\)|\s+free$", "", RegexOptions.IgnoreCase);
    public bool Imagem => Entra("image");
    public bool Pdf => Entra("pdf");
    bool Entra(string t) => (j["capabilities"]?["input"] as JsonArray)?.Any(x => (string?)x == t) == true;
    public string[] Esforcos { get; } = [.. (j["variants"] as JsonArray ?? []).Select(x => (string)x!["id"]!)];
    public bool Serve => (bool?)j["enabled"] == true && (string?)j["status"] != "deprecated" && (string?)j["type"] is null or "chat" && !Regex.IsMatch(Id, "guard|safety|translate|calibration");
}

/// <summary>O que o aplicativo inteiro enxerga: conta, modelos, conversas e o que está acontecendo agora.</summary>
public sealed class Estado
{
    public const string Padrao = "nvidia/nvidia/nemotron-3.5-lightning-30b-a3b";
    public static readonly (string Id, string Nome, string Curto, string Icone)[] Modos = [("conversa", "Conversa", "Responde com o que o modelo sabe", "message-circle"), ("pesquisa", "Pesquisa", "Procura na internet e cita as fontes", "globe"), ("agente", "Agente", "Cria arquivos e roda comandos num computador isolado", "bot")];
    public static readonly Dictionary<string, string> Provedores = new() { ["ollama"] = "No servidor do Tino", ["nvidia"] = "NVIDIA", ["google"] = "Google Gemini", ["xai"] = "Grok (xAI)", ["openai"] = "OpenAI", ["anthropic"] = "Claude (Anthropic)", ["moonshotai"] = "Kimi (Moonshot)", ["deepseek"] = "DeepSeek", ["mistral"] = "Mistral", ["groq"] = "Groq", ["openrouter"] = "OpenRouter", ["huggingface"] = "Hugging Face", ["perplexity"] = "Perplexity", ["togetherai"] = "Together AI", ["cerebras"] = "Cerebras", ["zai"] = "Z.AI" };
    public static readonly Dictionary<string, string> Esforco = new() { ["none"] = "Resposta direta", ["minimal"] = "Pensar o mínimo", ["low"] = "Pensar pouco", ["medium"] = "Pensar", ["high"] = "Pensar bastante", ["xhigh"] = "Pensar muito", ["max"] = "Pensar o máximo", ["pensar"] = "Pensar antes" };

    public Motor Motor { get; }
    public IPlataforma Plataforma { get; }
    public Ajustes Ajustes { get; }
    public Guardado Guardado { get; }
    public string Nome { get; private set; } = "";
    public string Email { get; private set; } = "";
    public Ferramenta[] Ferramentas { get; private set; } = [];
    public PedidoPronto[] Pedidos { get; private set; } = [];
    public List<Modelo> Modelos { get; private set; } = [];
    public List<Sessao>? Sessoes { get; private set; }
    public HashSet<string> Ativas { get; private set; } = [];
    public bool Ligado { get; private set; } = true;
    public event Action? MudouSessoes, MudouModelos, MudouLigacao, MudouConta;
    public event Action<string>? Aviso;
    public event Action<JsonNode>? Evento;
    CancellationTokenSource? _vida;
    readonly DispatcherTimer _logo;

    public Estado(Motor m, IPlataforma p, string? pasta = null)
    {
        Motor = m; Plataforma = p; Ajustes = Ajustes.Abre(pasta); Guardado = new(Ajustes.Pasta);
        _logo = new() { Interval = TimeSpan.FromMilliseconds(400) }; _logo.Tick += (_, _) => { _logo.Stop(); _ = LeSessoes(); };
        m.Passe = p.LePasse();
        m.Expirou += () => Dispatcher.UIThread.Post(() => { Desliga(); Avisar("Este aparelho foi desligado da conta. Entre de novo."); });
    }

    public void Avisar(string t) => Aviso?.Invoke(t);
    public Ferramenta? Ferramenta(string? id) => Ferramentas.FirstOrDefault(f => f.Id == id);
    public string NomeModo(string? id) => Ferramenta(id)?.Nome ?? Modos.FirstOrDefault(m => m.Id == id).Nome ?? "Conversa";
    public Modelo? AchaModelo(string chave) { var b = chave.Split('#')[0]; return Modelos.FirstOrDefault(m => m.Chave == b); }
    public string NomeModelo(string chave) => AchaModelo(chave)?.Nome ?? chave.Split('#')[0].Split('/')[^1];

    /// <summary>Depois de ligado à conta: lê tudo e fica ouvindo.</summary>
    public async Task Comeca()
    {
        _vida?.Cancel(); var v = _vida = new();
        if (Guardado.Le("conta") is { } c) Conta(c);
        if (Guardado.Le("sessoes") is JsonArray s) { Sessoes = [.. s.Select(x => new Sessao(x!))]; MudouSessoes?.Invoke(); }
        try { var e = await Motor.Pede("eu", onde: "app"); Conta(e!); Guardado.Poe("conta", e!); } catch (Erro e) { if (e.Codigo == 401) return; PoeLigado(false); }
        if (v.IsCancellationRequested) return;
        _ = Ouve(v.Token); await Task.WhenAll(LeModelos(), LeSessoes());
    }

    void Conta(JsonNode e)
    {
        Nome = (string?)e["nome"] ?? ""; Email = (string?)e["email"] ?? "";
        Ferramentas = [.. (e["ferramentas"] as JsonArray ?? []).Select(f => new Ferramenta((string)f!["id"]!, (string)f["nome"]!, (string?)f["curto"] ?? "", (string?)f["dica"] ?? "", (string?)f["icone"] ?? "", (bool?)f["maquina"] == true, [.. (f["exemplos"] as JsonArray ?? []).Select(x => ((string)x![0]!, (string)x[1]!))]))];
        Pedidos = [.. (e["pedidos"] as JsonArray ?? []).Select(p => new PedidoPronto((string)p!["nome"]!, (string)p["titulo"]!, (string)p["texto"]!, (string?)p["modo"]))];
        MudouConta?.Invoke();
    }

    public void Para() => _vida?.Cancel();
    public async Task Sai() { var p = Motor.Passe; if (p is not null) try { await Motor.Pede("sair", HttpMethod.Post, new JsonObject(), "app"); } catch (Erro) { } Desliga(); }
    public event Action? Saiu;
    void Desliga() { _vida?.Cancel(); Motor.Passe = null; Plataforma.GuardaPasse(null); Guardado.Limpa(); Sessoes = null; Modelos = []; Ativas = []; Nome = Email = ""; Saiu?.Invoke(); }

    void PoeLigado(bool v) { if (Ligado == v) return; Ligado = v; MudouLigacao?.Invoke(); }

    async Task Ouve(CancellationToken ct)
    {
        for (var n = 0; !ct.IsCancellationRequested;)
        {
            try
            {
                await foreach (var e in Motor.Eventos(ct))
                {
                    if (!Ligado || n > 0) { n = 0; PoeLigado(true); _ = LeSessoes(); if (Modelos.Count == 0) _ = LeModelos(); Evento?.Invoke(new JsonObject { ["type"] = "tino.voltou" }); }
                    Evento?.Invoke(e); var t = (string?)e["type"] ?? "";
                    if (Regex.IsMatch(t, @"^session\.(created|deleted|updated|renamed|execution|metadata|archived)")) { _logo.Stop(); _logo.Start(); }
                    if (t == "model.updated") _ = LeModelos();
                }
            }
            catch (OperationCanceledException) { return; }
            catch (Erro e) { if (e.Codigo == 401) return; }
            n++; if (n > 1) PoeLigado(false);
            try { await Task.Delay(Math.Min(20_000, 600 * (1 << Math.Min(n, 6))), ct); } catch (OperationCanceledException) { return; }
        }
    }

    public async Task LeModelos() { try { Modelos = [.. ((await Motor.Pede($"model?{Motor.Em(Motor.Raiz)}"))?["data"] as JsonArray ?? []).Select(x => new Modelo(x!)).Where(m => m.Serve)]; MudouModelos?.Invoke(); } catch (Erro e) { if (Ligado) Avisar(e.Message); } }
    public async Task LeSessoes()
    {
        try
        {
            var a = Motor.Pede("session?limit=100&order=desc"); var b = Motor.Pede("session/active"); await Task.WhenAll(a, b);
            var l = a.Result?["data"] as JsonArray ?? []; Sessoes = [.. l.Select(x => new Sessao(x!)).Where(s => !s.Filha && !s.Arquivada)];
            var antes = Ativas; Ativas = [.. (b.Result?["data"] as JsonObject ?? []).Select(x => x.Key)];
            Guardado.Poe("sessoes", l); MudouSessoes?.Invoke(); foreach (var id in antes.Except(Ativas)) Terminou?.Invoke(id);
        }
        catch (Erro e) { if (Ligado && e.Codigo != 401) Avisar(e.Message); Sessoes ??= []; MudouSessoes?.Invoke(); }
    }
    /// <summary>Uma conversa acabou de responder.</summary>
    public event Action<string>? Terminou;

    // ---------- conversar ----------
    public static JsonObject Ref(string v) { var p = v.Split('#'); var i = p[0].IndexOf('/'); var o = new JsonObject { ["providerID"] = p[0][..i], ["id"] = p[0][(i + 1)..] }; if (p.Length > 1) o["variant"] = p[1]; return o; }
    public static string Slug(string t) => Regex.Replace(Regex.Replace(t.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD), @"\p{M}", ""), "[^a-z0-9]+", "-").Trim('-') is var s && s.Length > 60 ? s[..60] : s;
    public static string NomeArquivo(string n) => Regex.Replace(n, @"[^\p{L}\p{N}._ -]", "_").TrimStart('.') is { Length: > 0 } x ? x : "arquivo";
    public static string TituloCurto(string t) { var l = Regex.Replace(Regex.Replace(t, @"```[\s\S]*?```", " "), @"\s+", " ").Trim(); return l.Length > 56 ? Regex.Replace(l[..56], @"\s\S*$", "") + "..." : l.Length > 0 ? l : "Conversa"; }
    public static bool FalaDeAft(string t) => Regex.IsMatch(t, @"\.aft\b|\baft\.toml\b|\bArcane\.[A-Z]|\bAFT\d{4}\b|(^|[\s""'`(])aft-lang\b|\b(linguagem|em|na|da|de|com|o que é|sobre|a) (a )?[""'`]?aft\b|```aft|\baft (run|check|test|new|fmt|guia|mcp|explain|praticar|build)\b", RegexOptions.IgnoreCase);
    /// <summary>Página, slide e cena saem de um molde: pensar antes só atrasa. Quem escolheu quanto pensar continua mandando.</summary>
    string Direto(string v, string modo) => !v.Contains('#') && modo is "slides" or "tresd" or "app" && !v.Contains('#') && AchaModelo(v)?.Esforcos.Contains("none") == true ? v + "#none" : v;

    public async Task<Sessao> Cria(string t, List<Anexo> anexos, string modelo, string modo, string? pasta = null)
    {
        if (Modelos.Count == 0) await LeModelos();
        var dir = pasta ?? Motor.Raiz;
        if (pasta is null && (modo == "agente" || Ferramenta(modo)?.Maquina == true))
        {
            var s = Slug(TituloCurto(t)); dir = $"{Motor.Tarefas}/{DateTime.UtcNow:yyyy-MM-dd-HH-mm}-{(s.Length == 0 ? "tarefa" : s[..Math.Min(28, s.Length)].Trim('-'))}";
            await Motor.Grava(dir + "/.tino", "\n"); foreach (var a in anexos) await Motor.Grava($"{dir}/{NomeArquivo(a.Nome)}", Convert.FromBase64String(a.Uri[(a.Uri.IndexOf(',') + 1)..]));
        }
        var r = await Motor.Pede("session", j: new JsonObject { ["title"] = TituloCurto(t.Length > 0 ? t : anexos.FirstOrDefault()?.Nome ?? ""), ["agent"] = modo == "conversa" && FalaDeAft(t) ? "aftdoc" : modo, ["model"] = Ref(Direto(modelo, modo)), ["location"] = new JsonObject { ["directory"] = dir } });
        var n = new Sessao(r!["data"]!); await Manda(n.Id, t, anexos); return n;
    }
    public Task Manda(string id, string t, List<Anexo> anexos)
    {
        var j = new JsonObject { ["text"] = t.Trim() is { Length: > 0 } x ? x : "Veja o anexo." };
        if (anexos.Count > 0) j["files"] = new JsonArray([.. anexos.Select(a => (JsonNode)new JsonObject { ["uri"] = a.Uri, ["name"] = a.Nome })]);
        return Motor.Pede($"session/{id}/prompt", j: j);
    }
    public async Task<bool> Faz(Func<Task> f) { try { await f(); return true; } catch (Erro e) { Avisar(e.Message); return false; } }
}
