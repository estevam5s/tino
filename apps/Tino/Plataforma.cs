namespace Tino;

/// <summary>O que cada sistema faz do seu jeito. Computador, Android e iPhone trazem a sua versão.</summary>
public interface IPlataforma
{
    /// <summary>Como o aparelho aparece na lista de aparelhos ligados.</summary>
    string Aparelho { get; }
    bool Celular { get; }
    /// <summary>O passe fica no cofre do sistema: Chaves do macOS e do iPhone, DPAPI no Windows, Keystore no Android.</summary>
    string? LePasse();
    void GuardaPasse(string? passe);
    void Fala(string texto, Action fim);
    void Cala();
    void Avisa(string titulo, string texto);
    /// <summary>Alvo do pacote publicado, para avisar de versão nova.</summary>
    string Alvo { get; }
}

public sealed class SemPlataforma : IPlataforma
{
    string? _p;
    public string Aparelho => "teste";
    public bool Celular { get; init; }
    public string? LePasse() => _p;
    public void GuardaPasse(string? passe) => _p = passe;
    public void Fala(string texto, Action fim) => fim();
    public void Cala() { }
    public void Avisa(string titulo, string texto) { }
    public string Alvo => "teste";
}
