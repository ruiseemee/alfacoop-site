using System.Net;
using System.Text.RegularExpressions;
using Ganss.Xss;
using Microsoft.AspNetCore.Components;

namespace Alfacoop.Web.Services;

/// <summary>Limpa o HTML do backoffice: remove estilos colados e tudo o que possa executar código.</summary>
public static partial class Html
{
    private static readonly HtmlSanitizer Sanitizer = Create();

    private static HtmlSanitizer Create()
    {
        var s = new HtmlSanitizer();
        s.AllowedTags.Clear();
        foreach (var t in new[] { "p", "br", "ul", "ol", "li", "b", "strong", "i", "em", "u", "a", "h3", "h4", "h5", "table", "thead", "tbody", "tr", "td", "th", "div" })
            s.AllowedTags.Add(t);
        s.AllowedAttributes.Clear();
        s.AllowedAttributes.Add("href");
        s.AllowedSchemes.Add("mailto");
        s.AllowedSchemes.Add("tel");
        s.KeepChildNodes = true;
        return s;
    }

    public static MarkupString Clean(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return default;
        var text = html.Replace("\uFEFF", "");
        // Os títulos h1/h2 do editor passam a h3 para não competir com os da página.
        text = HeadingRegex().Replace(text, "<$1h3");
        text = Sanitizer.Sanitize(text);
        for (var i = 0; i < 3; i++) text = EmptyRegex().Replace(text, "");
        // Uma única linha em branco entre parágrafos, como no editor.
        text = BlankRegex().Replace(text, "<div><br></div>");
        return new MarkupString(text);
    }

    /// <summary>Texto simples, com os blocos separados por espaço ou por <paramref name="separator"/>.</summary>
    public static string Text(string? html, string separator = " ")
    {
        if (string.IsNullOrWhiteSpace(html)) return "";
        var text = BlockRegex().Replace(html, "\n");
        text = WebUtility.HtmlDecode(TagRegex().Replace(text, "")).Replace("\uFEFF", "");
        var lines = text.Split('\n').Select(l => SpaceRegex().Replace(l, " ").Trim()).Where(l => l.Length > 0);
        return string.Join(separator, lines);
    }

    public static IReadOnlyList<string> Lines(string? html) =>
        Text(html, "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    public static string Excerpt(string? html, int max = 150)
    {
        var t = Text(html);
        return t.Length <= max ? t : t[..t.LastIndexOf(' ', max)] + "…";
    }

    [GeneratedRegex(@"<(/?)h[12]\b", RegexOptions.IgnoreCase)] private static partial Regex HeadingRegex();
    [GeneratedRegex(@"<(p|div|li|h3|h4|h5|b|strong)>(\s|&nbsp;)*</\1>|<p>(\s|&nbsp;|<br\s*/?>)*</p>", RegexOptions.IgnoreCase)] private static partial Regex EmptyRegex();
    [GeneratedRegex(@"(<div>(\s|&nbsp;)*<br\s*/?>(\s|&nbsp;)*</div>\s*)+", RegexOptions.IgnoreCase)] private static partial Regex BlankRegex();
    [GeneratedRegex(@"<(br|/?p|/?div|/?li|/?h\d)\b[^>]*>", RegexOptions.IgnoreCase)] private static partial Regex BlockRegex();
    [GeneratedRegex("<[^>]+>")] private static partial Regex TagRegex();
    [GeneratedRegex(@"\s+")] private static partial Regex SpaceRegex();
}
