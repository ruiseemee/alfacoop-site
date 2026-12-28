using System.Text.Json;

namespace Alfacoop.Web.Services;

/// <summary>Leitura tolerante do JSON do backoffice (/api/content).</summary>
public readonly struct Node(JsonElement? element)
{
    public Node this[string path]
    {
        get
        {
            var current = element;
            foreach (var part in path.Split('.'))
            {
                if (current is { ValueKind: JsonValueKind.Object } obj && obj.TryGetProperty(part, out var next))
                    current = next;
                else
                    return default;
            }
            return new Node(current);
        }
    }

    public bool Exists => element is not null;

    public JsonElement? Raw => element;

    public IEnumerable<Node> Items =>
        element is { ValueKind: JsonValueKind.Array } a
            ? a.EnumerateArray().Select(e => new Node(e))
            : [];

    /// <summary>O backoffice grava "null"/"undefined" como texto; são tratados como vazio.</summary>
    public string Value
    {
        get
        {
            var s = element switch
            {
                { ValueKind: JsonValueKind.String } e => e.GetString(),
                { ValueKind: JsonValueKind.Number } e => e.GetRawText(),
                _ => null
            };
            return s is null or "null" or "undefined" ? "" : s.Trim();
        }
    }

    /// <summary>Valor de um campo de secção ({ content_pt: ... }).</summary>
    public string Content => this["content_pt"].Value;

    /// <summary>Lista de cartões/imagens/ligações de uma secção, pela ordem definida no backoffice.</summary>
    public IReadOnlyList<Card> Cards(string list = "cards") => this[list].Items
        .Select(n => new Card(n["title_pt"].Value, n["body_pt"].Value, n["image"].Value,
            n["file"].Value, n["link"].Value, n["video"].Value,
            int.TryParse(n["order"].Value, out var o) ? o : int.MaxValue))
        .OrderBy(c => c.Order)
        .ToList();
}

public sealed record Card(string Title, string Body, string Image, string File, string Link, string Video, int Order);

public sealed record NewsItem(int Id, string Title, string Body, string Image, string Images, string Category,
    bool IsEvent, string Location, DateTime? EventDate, DateTime Published);
