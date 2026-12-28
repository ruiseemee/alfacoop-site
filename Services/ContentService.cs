using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace Alfacoop.Web.Services;

public sealed class CmsOptions
{
    public string BaseUrl { get; set; } = "https://www.alfacoop.pt/";
    public int CacheMinutes { get; set; } = 5;
    /// <summary>false = usa apenas a cópia local em Data/.</summary>
    public bool Live { get; set; } = true;
}

/// <summary>Obtém os dados da API existente; se falhar, usa a última resposta boa ou a cópia em Data/.</summary>
public sealed class ContentService(IHttpClientFactory http, IMemoryCache cache, IWebHostEnvironment env,
    Microsoft.Extensions.Options.IOptions<CmsOptions> options, ILogger<ContentService> log)
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, JsonElement> _lastGood = new();
    private readonly SemaphoreSlim _gate = new(1, 1);

    public async Task<Node> Content() => new(await Get("content", JsonValueKind.Object));

    public async Task<IReadOnlyList<NewsItem>> News()
    {
        var json = await Get("news", JsonValueKind.Array);
        return new Node(json).Items.Select(n => new NewsItem(
                int.TryParse(n["id"].Value, out var id) ? id : 0,
                n["title_pt"].Value, n["body_pt"].Value, n["image"].Value, n["images"].Value,
                n["category_name"].Value, n["event"].Value == "1", n["location"].Value,
                Date(n["date"].Value), Date(n["created_at"].Value) ?? default))
            .OrderByDescending(n => n.Published)
            .ToList();
    }

    public async Task<Node> Tv() => new(await Get("tv", JsonValueKind.Undefined, "alfacooptv"));

    private static DateTime? Date(string s) =>
        DateTime.TryParse(s, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var d) ? d : null;

    private async Task<JsonElement> Get(string name, JsonValueKind expected, string? endpoint = null)
    {
        if (cache.TryGetValue(name, out JsonElement cached)) return cached;

        await _gate.WaitAsync();
        try
        {
            if (cache.TryGetValue(name, out cached)) return cached;

            var value = await Fetch(name, expected, endpoint ?? name);
            cache.Set(name, value, TimeSpan.FromMinutes(Math.Max(1, options.Value.CacheMinutes)));
            return value;
        }
        finally { _gate.Release(); }
    }

    private async Task<JsonElement> Fetch(string name, JsonValueKind expected, string endpoint)
    {
        if (options.Value.Live)
        {
            try
            {
                using var stream = await http.CreateClient("cms").GetStreamAsync($"api/{endpoint}");
                using var doc = await JsonDocument.ParseAsync(stream);
                if (expected != JsonValueKind.Undefined && doc.RootElement.ValueKind != expected)
                    throw new JsonException($"Formato inesperado em api/{endpoint}");
                return _lastGood[name] = doc.RootElement.Clone();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                log.LogWarning(ex, "API indisponível ({Endpoint}); a usar cópia local.", endpoint);
            }
        }
        if (_lastGood.TryGetValue(name, out var last)) return last;
        using var local = JsonDocument.Parse(await File.ReadAllBytesAsync(Path.Combine(env.ContentRootPath, "Data", $"{name}.json")));
        return local.RootElement.Clone();
    }
}
