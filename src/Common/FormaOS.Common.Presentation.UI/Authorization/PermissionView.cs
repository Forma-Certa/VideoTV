using FormaOS.Common.Application.Shared.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
namespace FormaOS.Common.Presentation.UI.Authorization;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Maintainability", "CA1515:Considere tornar internos os tipos públicos", Justification = "<Pendente>")]
public sealed class PermissionView : AuthorizeView
{
    [Parameter]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "BL0007:Component parameters should be auto properties", Justification = "<Pendente>")]
    public PermissionRequirement Permissions
    {
        get => !string.IsNullOrEmpty(Policy) ?
                new PermissionRequirement(Policy) : null;

        set => Policy = value?.ToString();
    }

}

