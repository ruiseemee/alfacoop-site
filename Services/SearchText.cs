using System.Globalization;
using System.Text;

namespace Alfacoop.Web.Services;

/// <summary>Pesquisa sem distinguir maiúsculas nem acentos.</summary>
public static class SearchText
{
    private static readonly CompareInfo Compare = CultureInfo.GetCultureInfo("pt-PT").CompareInfo;
    private const CompareOptions Options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

    public static bool Matches(string text, string query) =>
        query.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(w => Compare.IndexOf(text, w, Options) >= 0);

    /// <summary>Todo o texto visível de uma página do backoffice.</summary>
    public static string Flatten(Node node)
    {
        var sb = new StringBuilder();
        Walk(node.Raw);
        return sb.ToString();

        void Walk(System.Text.Json.JsonElement? e)
        {
            switch (e?.ValueKind)
            {
                case System.Text.Json.JsonValueKind.Array:
                    foreach (var i in e.Value.EnumerateArray()) Walk(i);
                    break;
                case System.Text.Json.JsonValueKind.Object:
                    foreach (var p in e.Value.EnumerateObject())
                    {
                        if (p.Value.ValueKind == System.Text.Json.JsonValueKind.String)
                        {
                            var isText = p.Name is "title_pt" or "body_pt" or "local" or "stop"
                                || (p.Name == "content_pt" && e.Value.TryGetProperty("type", out var t) && t.GetString() == "text");
                            var s = isText ? Html.Text(p.Value.GetString()) : "";
                            if (s is not ("" or "null" or "undefined")) sb.Append(s).Append(' ');
                        }
                        else Walk(p.Value);
                    }
                    break;
            }
        }
    }

    public static string Snippet(string text, string query)
    {
        var word = query.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
        var at = Math.Max(0, Compare.IndexOf(text, word, Options) - 60);
        var length = Math.Min(160, text.Length - at);
        return (at > 0 ? "…" : "") + text.Substring(at, length).Trim() + (at + length < text.Length ? "…" : "");
    }
}
