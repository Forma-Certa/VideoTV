using Microsoft.AspNetCore.Components.Authorization;

namespace FormaOS.Common.Presentation.UI.Authorization;

public interface IApiAuthenticationStateProvider
{
    Task<bool> CheckAuthenticatedAsync();
    Task<AuthenticationState> GetAuthenticationStateAsync();
    void MarkUserAsLoggedOut();
    void NotifyAuthenticationStateChanged();
}
