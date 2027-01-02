using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;

namespace Tino;

public sealed class Erro(string texto, int codigo = 0) : Exception(texto) { public int Codigo => codigo; }

/// <summary>Tudo que o aplicativo pede ao servidor do Tino passa por aqui.</summary>
public sealed class Motor
{
    public const string Casa = "https://tino.77-216-203-35.sslip.io", Raiz = "/projetos", Projetos = Raiz + "/p", Tarefas = Raiz + "/tarefas", Criacoes = Raiz + "/criacoes";
    readonly HttpClient _h, _longo;
    public string Base { get; }
    public string? Passe { get; set; }
    public event Action? Expirou;

    public Motor(string? onde = null)
    {
        Base = (onde ?? Casa).TrimEnd('/');
        // sem redirecionamento: o passe nunca segue para outro endereço
        HttpClient faz(TimeSpan t) { var c = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, AutomaticDecompression = DecompressionMethods.All, UseCookies = false }) { Timeout = t }; c.DefaultRequestHeaders.UserAgent.ParseAdd($"TinoApp/{Versao}"); return c; }
        _h = faz(TimeSpan.FromSeconds(60)); _longo = faz(Timeout.InfiniteTimeSpan);
    }

    public static string Versao => typeof(Motor).Assembly.GetName().Version!.ToString(3);
    public static string Em(string d) => "location%5Bdirectory%5D=" + Uri.EscapeDataString(d);
    public static string Cod(string p) => string.Join('/', p.Split('/').Select(Uri.EscapeDataString));

    HttpRequestMessage Monta(HttpMethod m, string caminho, HttpContent? c)
    {
        var r = new HttpRequestMessage(m, Base + caminho) { Content = c };
        r.Headers.Add("x-tino", "1");
        if (Passe is { } p) r.Headers.Authorization = new AuthenticationHeaderValue("Bearer", p);
        return r;
    }

    async Task<HttpResponseMessage> Manda(HttpClient h, HttpRequestMessage r, CancellationToken ct)
    {
        HttpResponseMessage x;
        try { x = await h.SendAsync(r, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (HttpRequestException) { throw new Erro("Sem ligação com o servidor do Tino."); }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new Erro("O servidor demorou demais para responder."); }
        if (x.IsSuccessStatusCode) return x;
        using (x)
        {
            var cod = (int)x.StatusCode;
            if (cod == 401 && Passe is not null) { Passe = null; Expirou?.Invoke(); throw new Erro("Este aparelho foi desligado da conta. Entre de novo.", 401); }
            string? e = null; try { var j = JsonNode.Parse(await x.Content.ReadAsStringAsync(ct)); e = (string?)j?["erro"] ?? (cod < 500 ? (string?)j?["message"] ?? (string?)j?["data"]?["message"] : null); } catch (Exception) when (!ct.IsCancellationRequested) { }
            throw new Erro(e ?? (cod >= 500 ? "O motor não conseguiu fazer isso agora. Tente de novo." : $"Pedido recusado ({cod})."), cod);
        }
    }

    static HttpContent Json(JsonNode j) => new StringContent(j.ToJsonString(), Encoding.UTF8, "application/json");

    /// <summary>Pedido ao motor. Devolve o JSON, ou o texto dentro de um valor JSON.</summary>
    public async Task<JsonNode?> Pede(string p, HttpMethod? m = null, JsonNode? j = null, string onde = "motor", CancellationToken ct = default)
    {
        using var x = await Manda(_h, Monta(m ?? (j is null ? HttpMethod.Get : HttpMethod.Post), $"/api/{onde}/{p}", j is null ? null : Json(j)), ct);
        if (x.StatusCode == HttpStatusCode.NoContent) return null;
        string t; try { t = await x.Content.ReadAsStringAsync(ct); } catch (HttpRequestException) { throw new Erro("A ligação caiu no meio da resposta."); }
        return x.Content.Headers.ContentType?.MediaType?.Contains("json") == true ? JsonNode.Parse(t) : JsonValue.Create(t);
    }

    public async Task<byte[]> Bytes(string p, CancellationToken ct = default)
    {
        using var x = await Manda(_longo, Monta(HttpMethod.Get, p, null), ct);
        try { return await x.Content.ReadAsByteArrayAsync(ct); } catch (HttpRequestException) { throw new Erro("A ligação caiu no meio do arquivo."); }
    }
    public Task<byte[]> Arquivo(string dir, string nome) => Bytes($"/api/motor/fs/read/{Cod(nome)}?{Em(dir)}");
    public async Task<string> Texto(string dir, string nome) => Encoding.UTF8.GetString(await Arquivo(dir, nome));

    public async Task Grava(string caminho, byte[] dados)
    {
        var c = new ByteArrayContent(dados); c.Headers.ContentType = new("application/octet-stream");
        using var _ = await Manda(_longo, Monta(HttpMethod.Post, $"/api/motor/experimental/fs/write?{Em(Raiz)}&path={Uri.EscapeDataString(caminho)}", c), default);
    }
    public Task Grava(string caminho, string texto) => Grava(caminho, Encoding.UTF8.GetBytes(texto));

    public async Task<List<(string Nome, bool Pasta)>> Lista(string dir)
    {
        try { var l = await Pede($"fs/list?{Em(dir)}"); return [.. (l?["data"] as JsonArray ?? []).Select(x => (((string?)x!["path"] ?? "").TrimEnd('/'), (string?)x["type"] == "directory"))]; }
        catch (Erro e) when (e.Codigo is not 401 and not 0) { return []; }
    }

    /// <summary>Linhas JSON soltas, uma por vez: o andamento de um download no Ollama.</summary>
    public async IAsyncEnumerable<JsonNode> Linhas(string caminho, JsonNode j, [EnumeratorCancellation] CancellationToken ct)
    {
        using var x = await Manda(_longo, Monta(HttpMethod.Post, caminho, Json(j)), ct);
        using var s = new StreamReader(await x.Content.ReadAsStreamAsync(ct));
        while (await s.ReadLineAsync(ct) is { } l) if (l.Length > 0 && JsonNode.Parse(l) is { } n) yield return n;
    }

    /// <summary>O que acontece no motor, na hora em que acontece.</summary>
    public async IAsyncEnumerable<JsonNode> Eventos([EnumeratorCancellation] CancellationToken ct)
    {
        var r = Monta(HttpMethod.Get, "/api/motor/event", null); r.Headers.Accept.ParseAdd("text/event-stream");
        using var x = await Manda(_longo, r, ct);
        using var s = new StreamReader(await x.Content.ReadAsStreamAsync(ct));
        while (true)
        {
            // o motor manda sinal de vida; sem nada por 45 segundos, a ligação morreu sem avisar
            using var t = CancellationTokenSource.CreateLinkedTokenSource(ct); t.CancelAfter(45_000);
            string? l; try { l = await s.ReadLineAsync(t.Token); } catch (Exception e) when (e is IOException or OperationCanceledException && !ct.IsCancellationRequested) { throw new Erro("A ligação com o motor caiu."); }
            if (l is null) yield break;
            if (!l.StartsWith("data:")) continue;
            JsonNode? n = null; try { n = JsonNode.Parse(l.AsSpan(5).ToString()); } catch (System.Text.Json.JsonException) { }
            if (n is not null) yield return n;
        }
    }
}
