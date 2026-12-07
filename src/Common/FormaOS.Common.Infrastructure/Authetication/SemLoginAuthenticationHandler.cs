using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;

namespace FormaOS.Common.Infrastructure.Authetication;

/// <summary>
/// Autentica todo request como o usuário local, com o papel SuperUsuario
/// (que o PermissionAuthorizationHandler aceita para qualquer permissão).
/// </summary>
internal sealed class SemLoginAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    Microsoft.Extensions.Logging.ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string Esquema = "SemLogin";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(CustomClaimTypes.Sub, Guid.Empty.ToString()),
            new Claim(ClaimTypes.NameIdentifier, "usuario-local"),
            new Claim(ClaimTypes.Name, "Usuário local"),
            new Claim(ClaimTypes.Role, "SuperUsuario")
        ], Esquema);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Esquema);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static class CustomClaimTypes
    {
        public const string Sub = FormaOS.Common.Application.Shared.Authentication.CustomClaims.Sub;
    }
}
