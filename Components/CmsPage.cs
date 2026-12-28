using Alfacoop.Web.Services;
using Microsoft.AspNetCore.Components;

namespace Alfacoop.Web.Components;

/// <summary>Base das páginas: carrega o conteúdo e deduz a escola pelo endereço.</summary>
public abstract class CmsPage : ComponentBase
{
    [Inject] private ContentService ContentService { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    protected Node Root { get; private set; }
    protected School School { get; private set; } = Site.Colegio;

    protected override async Task OnParametersSetAsync()
    {
        var path = Navigation.ToBaseRelativePath(Navigation.Uri);
        School = Site.For(path.Split('/', '?')[0]);
        Root = await ContentService.Content();
    }

    /// <summary>Secção do backoffice; no ensino profissional as chaves têm o sufixo "_pro".</summary>
    protected Node Page(string key) => Root[key + School.Suffix];
}
