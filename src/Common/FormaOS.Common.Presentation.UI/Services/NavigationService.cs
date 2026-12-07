using FormaOS.Common.Application.Shared.Authorization;
using FormaOS.Common.Presentation.UI.Pages;


namespace FormaOS.Common.Presentation.UI.Services;
internal sealed class NavigationService : INavigationService
{
    private readonly IReadOnlyList<INavigationItem> _navigationItems;

    public NavigationService()
    {
        _navigationItems = new[] { new NavigationItem("Home","",null , nameof(IndexViewModel)) };
    }

    public Task<IReadOnlyList<INavigationItem>> GetNavigationItemsAsync()
        => Task.FromResult(_navigationItems);
}
