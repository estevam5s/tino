using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Markdig;
using Markdig.Extensions.Tables;
using Markdig.Extensions.TaskLists;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using Inline = Markdig.Syntax.Inlines.Inline;

namespace Tino;

public sealed record Criacao(string Tipo, string Texto, string Titulo, byte[]? Imagem = null, (string Dir, string Nome)? Arquivo = null);

/// <summary>Texto que dá para selecionar e com links que abrem no toque.</summary>
public sealed class Texto : SelectableTextBlock
{
    readonly List<(int De, int Ate, string Url)> _l = [];
    protected override Type StyleKeyOverride => typeof(SelectableTextBlock);
    public static Action<string> Abre { get; set; } = _ => { };
    internal int Tam;
    public Texto() { TextWrapping = TextWrapping.Wrap; Inlines = []; }
    internal void Link(int de, int ate, string u) => _l.Add((de, ate, u));
    string? Sob(PointerEventArgs e)
    {
        if (_l.Count == 0) return null; var p = e.GetPosition(this) - new Point(Padding.Left, Padding.Top); var h = TextLayout.HitTestPoint(p);
        return h.IsInside ? _l.FirstOrDefault(x => h.TextPosition >= x.De && h.TextPosition < x.Ate).Url : null;
    }
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_l.Count > 0) { var u = Sob(e); Cursor = new(u is null ? StandardCursorType.Ibeam : StandardCursorType.Hand); ToolTip.SetTip(this, u); } }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); if (SelectionStart == SelectionEnd && Sob(e) is { } u) Abre(u); }
}

/// <summary>Markdown em controles de verdade. Nada de HTML, imagem de fora ou link que rode script.</summary>
public static class Md
{
    static readonly MarkdownPipeline Linha = new MarkdownPipelineBuilder().UsePipeTables().UseEmphasisExtras(Markdig.Extensions.EmphasisExtras.EmphasisExtraOptions.Strikethrough).UseAutoLinks().UseTaskLists().Build();
    public static readonly string[] Abrem = ["html", "svg", "markdown", "md", "csv"];
    static readonly Dictionary<string, string> Nomes = new() { ["html"] = "HTML", ["svg"] = "SVG", ["md"] = "Markdown", ["markdown"] = "Markdown", ["csv"] = "Tabela CSV", ["js"] = "JavaScript", ["javascript"] = "JavaScript", ["ts"] = "TypeScript", ["typescript"] = "TypeScript", ["python"] = "Python", ["py"] = "Python", ["bash"] = "Terminal", ["sh"] = "Terminal", ["json"] = "JSON", ["css"] = "CSS", ["sql"] = "SQL", ["csharp"] = "C#", ["cs"] = "C#", ["aft"] = "Aft", ["text"] = "Texto", ["txt"] = "Texto" };
    public static string NomeLingua(string l) => Nomes.GetValueOrDefault(l, l);

    /// <summary>Alguns modelos mandam a página solta, sem marcar como código. Aqui ela ganha a marca.</summary>
    public static string Cerca(string t)
    {
        t = Regex.Replace(t, @"^(`{3,})(?:markdown|md|text|txt|xml)?[ \t]*\n(?=\s*(<!doctype html|<html[\s>]|<svg[\s>]))", m => $"{m.Groups[1].Value}{(m.Groups[2].Value.StartsWith("<svg", StringComparison.OrdinalIgnoreCase) ? "svg" : "html")}\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
        var a = Regex.Match(t, @"<!doctype html|<html[\s>]|^\s*<svg[\s>]", RegexOptions.IgnoreCase | RegexOptions.Multiline); if (!a.Success || Regex.Count(t[..a.Index], @"^\s*```", RegexOptions.Multiline) % 2 == 1) return t;
        var r = t[a.Index..]; var svg = Regex.IsMatch(r, @"^\s*<svg", RegexOptions.IgnoreCase); var f = Regex.Match(r, svg ? "</svg>" : "</html>", RegexOptions.IgnoreCase); var c = f.Success ? r[..(f.Index + f.Length)] : r; var q = c.Contains("```") ? "````" : "```";
        return $"{t[..a.Index].TrimEnd()}\n\n{q}{(svg ? "svg" : "html")}\n{c.Trim()}\n{q}\n\n{r[c.Length..].TrimStart()}".Trim();
    }
    public static Criacao? Acha(string t) { var m = Regex.Match(Cerca(t), @"(`{3,})(html|svg)[^\n]*\n([\s\S]*?)\n\1", RegexOptions.IgnoreCase); if (!m.Success || m.Groups[3].Value.Trim().Length < 40) return null; var k = m.Groups[2].Value.ToLowerInvariant(); return new(k, m.Groups[3].Value, Titulo(m.Groups[3].Value, k)); }
    public static string Titulo(string t, string k) { foreach (var r in new[] { "<title[^>]*>([^<]{2,80})</title>", "<h1[^>]*>([^<]{2,80})</h1>", @"(?m)^#\s+(.{2,80})$" }) if (Regex.Match(t, r, RegexOptions.IgnoreCase) is { Success: true } m) return System.Net.WebUtility.HtmlDecode(m.Groups[1].Value).Trim(); return $"Criação em {NomeLingua(k)}"; }

    public static Control Faz(string t, double letra = 1, Action<Criacao>? abre = null, Action<string>? copia = null) => new Obra(letra, abre, copia).Blocos(Markdown.Parse(Cerca(t), Linha), 0);

    sealed class Obra(double letra, Action<Criacao>? abre, Action<string>? copia)
    {
        double Base => 16 * letra;
        public StackPanel Blocos(ContainerBlock b, int fundo)
        {
            var p = new StackPanel { Spacing = fundo == 0 ? 13 : 6 };
            foreach (var x in b) if (Bloco(x, fundo) is { } c) p.Children.Add(c);
            return p;
        }
        Control? Bloco(Block b, int fundo) => b switch
        {
            HeadingBlock h => Tx(h.Inline, h.Level switch { 1 => 23, 2 => 20, 3 => 17, _ => 16 } * letra, FontWeight.SemiBold).Cabe(0, 8),
            FencedCodeBlock c => Codigo((c.Info ?? "").Split(' ')[0].ToLowerInvariant(), c.Lines.ToString()),
            CodeBlock c => Codigo("", c.Lines.ToString()),
            ParagraphBlock p => Tx(p.Inline, Base),
            ListBlock l => Lista(l, fundo),
            QuoteBlock q => new Border { Child = Blocos(q, fundo + 1), Padding = new(16, 0, 0, 0), BorderThickness = new(3, 0, 0, 0), Opacity = .88 }.Cor(Border.BorderBrushProperty, "sol"),
            ThematicBreakBlock => U.Traco().Cabe(0, 8, 0, 8),
            Table t => Tabela(t),
            HtmlBlock h => new Texto { FontSize = Base, Text = h.Lines.ToString(), Inlines = null },
            LinkReferenceDefinitionGroup => null,
            ContainerBlock c => Blocos(c, fundo + 1),
            _ => null,
        };
        Control Lista(ListBlock l, int fundo)
        {
            var p = new StackPanel { Spacing = 6 }; var n = l.IsOrdered && int.TryParse(l.OrderedStart, out var o) ? o : 1;
            foreach (var i in l.Cast<ListItemBlock>())
            {
                var feita = (i.FirstOrDefault() as ParagraphBlock)?.Inline?.FirstChild as TaskList;
                Control m = feita is not null ? U.Ic(feita.Checked ? "circle-check" : "square", 15, "t3").Com(x => { x.VerticalAlignment = VerticalAlignment.Top; x.Margin = new(0, Base * .3, 0, 0); }) : new TextBlock { Text = l.IsOrdered ? $"{n++}." : fundo % 2 == 0 ? "•" : "◦", FontSize = Base, LineHeight = Math.Round(Base * 1.6), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new(0, 0, 9, 0) }.Cor(TextBlock.ForegroundProperty, "t3");
                p.Children.Add(new Grid { ColumnDefinitions = [new(GridLength.Auto) { MinWidth = l.IsOrdered ? 28 : 22 }, new(GridLength.Star)], Children = { m, Blocos(i, fundo + 1).Em(1) } });
            }
            return p;
        }
        Control Tabela(Table t)
        {
            var g = new Grid { HorizontalAlignment = HorizontalAlignment.Left }; var cols = t.OfType<TableRow>().Max(r => r.Count); for (var i = 0; i < cols; i++) g.ColumnDefinitions.Add(new(GridLength.Auto) { MaxWidth = 360 }); var y = 0;
            foreach (var r in t.OfType<TableRow>()) { g.RowDefinitions.Add(new(GridLength.Auto)); var x = 0; foreach (var c in r.OfType<TableCell>()) { var tx = Tx((c.FirstOrDefault() as ParagraphBlock)?.Inline, 14.5 * letra, r.IsHeader ? FontWeight.SemiBold : FontWeight.Normal); g.Children.Add(new Border { Child = tx, Padding = new(0, 9, 22, 9), BorderThickness = new(0, 0, 0, 1) }.Cor(Border.BorderBrushProperty, "linha").Em(x++, y)); } y++; }
            return new ScrollViewer { Content = g, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalAlignment = HorizontalAlignment.Left };
        }
        Control Codigo(string l, string t)
        {
            var nome = U.T(NomeLingua(l.Length == 0 ? "text" : l), 12.5, "t3"); var bts = U.Lin(2);
            if (abre is not null && Abrem.Contains(l)) bts.Children.Add(U.Bt(U.H("Abrir", 12.5), () => abre(new(l, t, Titulo(t, l))), "modo").Com(b => b.Height = 28));
            if (copia is not null) { var b = U.Bt(U.H("Copiar", 12.5), null, "fraco"); b.Height = 28; b.Padding = new(10, 0); b.Click += async (_, _) => { copia(t); b.Content = U.H("Copiado", 12.5); await Task.Delay(1500); b.Content = U.H("Copiar", 12.5); }; bts.Children.Add(b); }
            var cod = new Texto { FontSize = 13.5 * letra, LineHeight = Math.Round(13.5 * letra * 1.62), TextWrapping = TextWrapping.NoWrap, Margin = new(16, 12, 16, 14) }.Cor(TextBlock.FontFamilyProperty, "Mono"); Pinta(cod, t.Length > 60_000 ? t[..60_000] : t, l);
            return new Border { CornerRadius = new(14), BorderThickness = new(1), ClipToBounds = true, Child = U.Col(0, new Border { Padding = new(14, 4, 6, 4), BorderThickness = new(0, 0, 0, 1), MinHeight = 37, Child = U.Gr("*,Auto", nome, bts) }.Cor(Border.BorderBrushProperty, "linha"), new ScrollViewer { Content = cod, MaxHeight = 460, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto }) }.Cor(Border.BackgroundProperty, "f1").Cor(Border.BorderBrushProperty, "linha");
        }
        Texto Tx(ContainerInline? i, double tam, FontWeight peso = FontWeight.Normal)
        {
            var t = new Texto { FontSize = tam, LineHeight = Math.Round(tam * 1.6), FontWeight = peso }; if (i is not null) Dentro(t, i, new()); return t;
        }
        record struct Jeito(bool Forte, bool Italico, bool Risca, bool Link);
        void Poe(Texto t, string s, Jeito j, bool cod = false)
        {
            if (s.Length == 0) return; var r = new Run(s); if (j.Forte) r.FontWeight = FontWeight.SemiBold; if (j.Italico) r.FontStyle = FontStyle.Italic;
            if (j.Link || j.Risca) r.TextDecorations = j.Risca ? TextDecorations.Strikethrough : TextDecorations.Underline;
            if (cod) { r.Cor(TextElement.FontFamilyProperty, "Mono"); r.FontSize = t.FontSize * .88; r.Cor(TextElement.BackgroundProperty, "f2"); }
            t.Inlines!.Add(r); t.Tam += s.Length;
        }
        void Dentro(Texto t, ContainerInline c, Jeito j)
        {
            foreach (var x in c) switch (x)
                {
                    case LiteralInline l: Poe(t, l.Content.ToString(), j); break;
                    case CodeInline k: Poe(t, $"\u2009{k.Content}\u2009", j, true); break;
                    case LineBreakInline q: Poe(t, q.IsHard ? "\n" : " ", j); break;
                    case EmphasisInline e: Dentro(t, e, e.DelimiterChar == '~' ? j with { Risca = true } : e.DelimiterCount >= 2 ? j with { Forte = true } : j with { Italico = true }); break;
                    case LinkInline { IsImage: true } g: Dentro(t, g, j); break;
                    case LinkInline k: { var de = t.Tam; var ok = Regex.IsMatch(k.Url ?? "", "^(https?:|mailto:)", RegexOptions.IgnoreCase); Dentro(t, k, j with { Link = ok }); if (ok) t.Link(de, t.Tam, k.Url!); break; }
                    case AutolinkInline a: { var de = t.Tam; Poe(t, a.Url, j with { Link = true }); t.Link(de, t.Tam, a.IsEmail ? "mailto:" + a.Url : a.Url); break; }
                    case HtmlEntityInline h: Poe(t, h.Transcoded.ToString(), j); break;
                    case HtmlInline h: Poe(t, Regex.IsMatch(h.Tag, "^<br", RegexOptions.IgnoreCase) ? "\n" : h.Tag, j); break;
                    case TaskList: break;
                    case ContainerInline k: Dentro(t, k, j); break;
                }
        }
        const string Palavras = "abstract action adopt and as async await blueprint bool break case catch class const continue cycle def default del do else elif end enum except export extends false False finally fn for from func function given global go handle if implements import in int interface is lambda let match monitor mut namespace new nil None not null or orif otherwise out package pass persist private protected public raise return self spawn static string struct super switch this throw trait true True try type typeof using var void while with yield yes no SELECT FROM WHERE JOIN LEFT RIGHT INNER ON GROUP BY ORDER INSERT INTO VALUES UPDATE SET DELETE CREATE TABLE LIMIT AND OR NOT NULL AS";
        static readonly HashSet<string> Chaves = [.. Palavras.Split(' ')];
        static readonly Regex Peca = new(@"(?<c>//[^\n]*|/\*[\s\S]*?\*/|<!--[\s\S]*?-->)|(?<h>(?<=^|\s)\#[^\n]*)|(?<s>""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])*'|`(?:\\.|[^`\\])*`)|(?<n>\b\d[\d_.]*\b)|(?<p>\b[A-Za-z_]\w*\b)", RegexOptions.Compiled | RegexOptions.Multiline, TimeSpan.FromMilliseconds(400));
        static void Pinta(Texto t, string s, string l)
        {
            void so(string x, string? k) { if (x.Length == 0) return; var r = new Run(x); if (k is not null) r.Cor(TextElement.ForegroundProperty, k); t.Inlines!.Add(r); }
            if (l is "" or "text" or "txt" or "md" or "markdown" or "csv" || s.Length > 24_000) { so(s, null); return; }
            var cerquilha = l is "py" or "python" or "sh" or "bash" or "yaml" or "yml" or "toml" or "ruby" or "rb" or "aft"; var i = 0;
            try { foreach (Match m in Peca.Matches(s)) { var k = m.Groups["c"].Success || m.Groups["h"].Success && cerquilha ? "t3" : m.Groups["s"].Success ? "cTexto" : m.Groups["n"].Success ? "cNumero" : m.Groups["p"].Success && Chaves.Contains(m.Value) ? "cPalavra" : null; if (k is null) continue; so(s[i..m.Index], null); so(m.Value, k); i = m.Index + m.Length; } } catch (RegexMatchTimeoutException) { }
            so(s[i..], null);
        }
    }
}
