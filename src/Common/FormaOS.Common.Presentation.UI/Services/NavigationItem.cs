using FormaOS.Common.Application.Shared.Authorization;

namespace FormaOS.Common.Presentation.UI.Services;

public sealed record NavigationItem(
     string Menu,string Icone , PermissionRequirement? Permissao, string? ViewModel = null) : INavigationItem
{
    public ICollection<INavigationItem>? NavigationItems { get; set; }

}

