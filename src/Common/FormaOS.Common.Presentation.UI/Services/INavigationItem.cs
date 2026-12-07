using FormaOS.Common.Application.Shared.Authorization;

namespace FormaOS.Common.Presentation.UI.Services;

public interface INavigationItem
{
    string? ViewModel { get; }
    string Icone { get; }
    string Menu { get; }
    PermissionRequirement? Permissao { get; }
    ICollection<INavigationItem>? NavigationItems { get; }

}
