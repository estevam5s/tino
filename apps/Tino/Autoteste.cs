using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Tino;

/// <summary>Confere, no aparelho de verdade, o que a prova sem janela não alcança: o cofre do sistema e o quadro isolado. Só roda quando a montagem pede.</summary>
public static class Autoteste
{
    public static async Task<bool> Roda(Action<string> diz, Action? foto = null)
    {
        try
        {
            for (var i = 0; i < 300 && App.Tela is null; i++) await Task.Delay(100); await Task.Delay(2500); diz("ok abriu"); foto?.Invoke(); var e = App.Tela!.Estado; var bom = true;
            e.Plataforma.GuardaPasse("passe-de-prova"); var v = e.Plataforma.LePasse(); diz(v == "passe-de-prova" ? "ok guarda o passe" : "FALHOU guarda do passe"); bom &= v == "passe-de-prova"; e.Plataforma.GuardaPasse(null); if (e.Plataforma.LePasse() is not null) { diz("FALHOU apagar o passe"); bom = false; }
            App.Tela.Previa(new("html", "<!doctype html><title>Prova</title><body style='background:#ffb800;font:40px sans-serif'><p>Página isolada</p><script>fetch('https://example.com').then(function(){throw new Error('REDE ABERTA')},function(){setTimeout(function(){throw new Error('pagina rodou sem rede')},50)})</script>", "Prova")); var r = "";
            for (var i = 0; i < 300 && r.Length == 0; i++) { await Task.Delay(100); r = App.Tela.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").FirstOrDefault(t => t.Contains("deu erro") || t.Contains("não tem o componente")) ?? ""; }
            var iso = r.Contains("pagina rodou sem rede"); diz(iso ? "ok página isolada" : $"FALHOU página isolada: {(r.Length > 0 ? r : "sem resposta do quadro")}"); diz("fim"); return bom && iso;
        }
        catch (Exception x) { diz("FALHOU " + x); diz("fim"); return false; }
    }
}
