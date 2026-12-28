namespace Alfacoop.Web.Services;

/// <summary>Endereços dos ficheiros carregados no backoffice.</summary>
public sealed class Media(Microsoft.Extensions.Options.IOptions<CmsOptions> options)
{
    private string Root => options.Value.BaseUrl.TrimEnd('/');
    public string Image(string name) => $"{Root}/assets/images/{Uri.EscapeDataString(name)}";
    public string File(string name) => $"{Root}/files/{Uri.EscapeDataString(name)}";

    /// <summary>Destino de um cartão: ligação externa ou ficheiro. Só aceita http(s) e caminhos locais.</summary>
    public string Target(Card card)
    {
        if (card.Link.Length > 0) return Safe(card.Link);
        return card.File.Length > 0 ? File(card.File) : "";
    }

    public static string Safe(string url)
    {
        url = url.Trim();
        return url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? url : "";
    }

    public static string YouTubeId(string url)
    {
        var m = System.Text.RegularExpressions.Regex.Match(url, @"(?:youtu\.be/|[?&]v=|/embed/)([A-Za-z0-9_-]{11})");
        return m.Success ? m.Groups[1].Value : "";
    }
}
