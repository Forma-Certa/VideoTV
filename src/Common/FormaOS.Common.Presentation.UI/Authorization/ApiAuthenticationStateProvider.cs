using System.Security.Claims;
using FormaOS.Common.Presentation.UI.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace FormaOS.Common.Presentation.UI.Authorization;

/// <summary>
/// Versão sem login: o usuário é sempre o "Usuário local", com o papel SuperUsuario
/// (que o PermissionAuthorizationHandler aceita para qualquer permissão).
/// Para voltar ao login por JWT, restaure a leitura do token e das permissões vindas da API.
/// </summary>
internal sealed class ApiAuthenticationStateProvider : AuthenticationStateProvider, IApiAuthenticationStateProvider
{
    private static readonly AuthenticationState UsuarioLocal = new(new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.Name, "Usuário local"),
            new Claim(ClaimTypes.Role, "SuperUsuario")
        ],
        "SemLogin")));

    // Mantido para que o restante da UI continue recebendo ApiModuloClientBase pelo mesmo contrato do projeto original.
    public ApiAuthenticationStateProvider(ApiModuloClientBase _)
    {
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() => Task.FromResult(UsuarioLocal);

    public void NotifyAuthenticationStateChanged()
        => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    public void MarkUserAsLoggedOut()
    {
        // Sem login: não há o que deslogar.
    }

    public Task<bool> CheckAuthenticatedAsync() => Task.FromResult(true);
}
