using System.Text.Json.Nodes;

namespace Tino;

/// <summary>Preferências deste aparelho.</summary>
public sealed class Ajustes
{
    readonly JsonObject _j; readonly string _arq;
    public string Pasta { get; }
    Ajustes(string pasta) { Pasta = pasta; _arq = Path.Combine(pasta, "ajustes.json"); try { _j = JsonNode.Parse(File.ReadAllText(_arq)) as JsonObject ?? []; } catch (Exception) { _j = []; } }
    public static Ajustes Abre(string? pasta = null)
    {
        pasta ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create), "Tino"); Directory.CreateDirectory(pasta);
        if (!OperatingSystem.IsWindows()) try { File.SetUnixFileMode(pasta, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute); } catch (Exception) { }
        return new(pasta);
    }
    T Le<T>(string k, T padrao) { try { return _j[k] is { } n ? n.GetValue<T>() : padrao; } catch (Exception) { return padrao; } }
    void Poe<T>(string k, T v) { _j[k] = JsonValue.Create(v); try { File.WriteAllText(_arq + ".novo", _j.ToJsonString()); File.Move(_arq + ".novo", _arq, true); } catch (IOException) { } Mudou?.Invoke(); }
    public event Action? Mudou;
    public string Tema { get => Le("tema", "sistema"); set => Poe("tema", value); }
    public string Modelo { get => Le("modelo", Estado.Padrao); set => Poe("modelo", value); }
    public bool Menu { get => Le("menu", true); set => Poe("menu", value); }
    public double Letra { get => Math.Clamp(Le("letra", 1.0), .85, 1.4); set => Poe("letra", value); }
    public bool Avisos { get => Le("avisos", true); set => Poe("avisos", value); }
    public bool Fundo { get => Le("fundo", false); set => Poe("fundo", value); }
    public bool Guardar { get => Le("guardar", true); set => Poe("guardar", value); }
    public string Janela { get => Le("janela", ""); set => Poe("janela", value); }
    public string Rascunho(string k) => Le("r_" + k, "");
    public void Rascunho(string k, string v) { if (v.Length == 0) { if (_j.Remove("r_" + k)) Poe("_", 0); } else Poe("r_" + k, v); }
}

/// <summary>As últimas conversas ficam neste aparelho para ler sem internet. Saem quando a pessoa sai da conta.</summary>
public sealed class Guardado(string pasta)
{
    readonly string _d = Path.Combine(pasta, "guardado");
    string Arq(string k) => Path.Combine(_d, string.Concat(k.Where(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-')) + ".json");
    public bool Ligado { get; set; } = true;
    public JsonNode? Le(string k) { try { return JsonNode.Parse(File.ReadAllText(Arq(k))); } catch (Exception) { return null; } }
    public void Poe(string k, JsonNode v)
    {
        if (!Ligado && k != "conta") return;
        try { Directory.CreateDirectory(_d); File.WriteAllText(Arq(k) + "~", v.ToJsonString()); File.Move(Arq(k) + "~", Arq(k), true); foreach (var f in new DirectoryInfo(_d).GetFiles("ses_*.json").OrderByDescending(f => f.LastWriteTimeUtc).Skip(40)) f.Delete(); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
    public void Tira(string k) { try { File.Delete(Arq(k)); } catch (IOException) { } }
    public void Limpa() { try { if (Directory.Exists(_d)) Directory.Delete(_d, true); } catch (IOException) { } }
}
