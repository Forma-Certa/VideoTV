namespace FormaOS.Common.Presentation.UI.Services;

public interface INavigationService
{
    Task<IReadOnlyList<INavigationItem>> GetNavigationItemsAsync();
}
