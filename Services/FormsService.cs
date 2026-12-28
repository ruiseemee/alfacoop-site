using System.Text;
using System.Text.Json;

namespace Alfacoop.Web.Services;

public sealed class FormsOptions
{
    /// <summary>Só quando ativo é que os formulários são enviados para a API.</summary>
    public bool Enabled { get; set; }
}

/// <summary>Reencaminha os formulários para os mesmos endereços usados pelo site atual.</summary>
public sealed class FormsService(IHttpClientFactory http, Microsoft.Extensions.Options.IOptions<FormsOptions> options, ILogger<FormsService> log)
{
    public bool Enabled => options.Value.Enabled;

    public Task<bool> Contact(string type, string name, string phone, string email, string body) => Send("api/contact",
        () => new MultipartFormDataContent
        {
            { new StringContent(type), "type" }, { new StringContent(name), "name" }, { new StringContent(phone), "phone" },
            { new StringContent(email), "email" }, { new StringContent(body), "body" },
        });

    public Task<bool> Subscribe(string email) => Send("api/subscribe", () => new StringContent(JsonSerializer.Serialize(new { email }), Encoding.UTF8, "application/json"));

    private async Task<bool> Send(string path, Func<HttpContent> content)
    {
        if (!Enabled) return false;
        try
        {
            using var response = await http.CreateClient("cms").PostAsync(path, content());
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            log.LogError(ex, "Falha no envio para {Path}", path);
            return false;
        }
    }
}
