using System.Globalization;
using System.Threading.RateLimiting;
using Alfacoop.Web.Components;
using Alfacoop.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

var culture = CultureInfo.GetCultureInfo("pt-PT");
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.AddRazorComponents();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(o => o.EnableForHttps = false);
builder.Services.Configure<CmsOptions>(builder.Configuration.GetSection("Cms"));
builder.Services.Configure<FormsOptions>(builder.Configuration.GetSection("Forms"));
builder.Services.AddHttpClient("cms", (sp, client) =>
{
    var cms = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<CmsOptions>>().Value;
    client.BaseAddress = new Uri(cms.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(8);
});
builder.Services.AddSingleton<ContentService>();
builder.Services.AddSingleton<Media>();
builder.Services.AddScoped<FormsService>();

// Atrás de um proxy (Coolify/Traefik) o IP do visitante vem nos cabeçalhos X-Forwarded-*.
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

// Limite de envios de formulários por visitante.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        HttpMethods.IsPost(ctx.Request.Method)
            ? RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "?",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1) })
            : RateLimitPartition.GetNoLimiter(""));
});

var app = builder.Build();

app.UseForwardedHeaders();
// Versão de demonstração: não deve aparecer nos motores de busca.
if (app.Configuration.GetValue<bool>("Preview"))
    app.Use((context, next) =>
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        return next(context);
    });
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/erro", createScopeForErrors: true);
app.UseStatusCodePagesWithReExecute("/nao-encontrado", createScopeForStatusCodePages: true);
app.UseResponseCompression();
app.UseRateLimiter();
app.UseAntiforgery();
app.MapStaticAssets();

// Endereços do site atual que mudam de sítio.
foreach (var (from, to) in new (string, string)[]
{
    ("/colegio/vida_escolar", "/colegio/vida-escolar"), ("/profissional/vida_escolar", "/profissional/vida-escolar"),
    ("/colegio/emaei", "/colegio/educacao/emaei"), ("/colegio/cambridge_english", "/colegio/educacao/cambridge-english"),
    ("/colegio/media", "/colegio/noticias-e-eventos"), ("/profissional/media", "/profissional/noticias-e-eventos"),
    ("/musica", "/colegio/musica"), ("/cooperativa", "/"),
})
    app.MapGet(from, () => Results.Redirect(to));

app.MapRazorComponents<App>();
app.Run();
