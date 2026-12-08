using FormaOS.Modulo.VideoTV.Presentation.UI.Gerenciamento;

namespace FormaOS.Modulo.VideoTV.Presentation.UI;
internal sealed class NavigationServices : INavigationService
{
    private readonly IReadOnlyList<INavigationItem> _navigationItems;
    public NavigationServices()
    {
        var gerenciamento = new NavigationItem(
            "Gerenciamento",
            "tv",
            Autorizacoes.GerenciadorTVCriar,
            nameof(GerenciamentoViewModel));

        _navigationItems = [gerenciamento];
    }
    public Task<IReadOnlyList<INavigationItem>> GetNavigationItemsAsync()
        => Task.FromResult(_navigationItems);
}
