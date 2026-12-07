using FormaOS.Modulo.VideoTV.Presentation.UI.Exibir;
using FormaOS.Modulo.VideoTV.Presentation.UI.Gerenciamento;

namespace FormaOS.Modulo.VideoTV.Presentation.UI;
internal sealed class NavigationServices : INavigationService
{
    private readonly IReadOnlyList<INavigationItem> _navigationItems;
    public NavigationServices()
    {
        var navegadorModulo = new NavigationItem("VideoTV", "", Autorizacoes.GerenciadorTVLer);
            var gerenciador = new NavigationItem("Gerenciador Tvs", "", Autorizacoes.GerenciadorTVCriar, nameof(GerenciamentoViewModel));
        
        navegadorModulo.NavigationItems = new[] { gerenciador};
        _navigationItems = new[] { navegadorModulo };
    }
    public Task<IReadOnlyList<INavigationItem>> GetNavigationItemsAsync()
        => Task.FromResult(_navigationItems);
}
