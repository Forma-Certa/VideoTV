using Microsoft.AspNetCore.Authentication;

namespace FormaOS.Common.Infrastructure.Authetication;
internal static class AuthenticationExtensions
{
    // Sem login por enquanto: todo request é autenticado como o usuário local (veja SemLoginAuthenticationHandler).
    // Para voltar a usar JWT/Keycloak, troque o esquema abaixo por AddJwtBearer().
    internal static IServiceCollection AddAuthenticationInternal(this IServiceCollection services)
    {
        services.AddAuthorization();
        services
            .AddAuthentication(SemLoginAuthenticationHandler.Esquema)
            .AddScheme<AuthenticationSchemeOptions, SemLoginAuthenticationHandler>(SemLoginAuthenticationHandler.Esquema, null);
        services.AddHttpContextAccessor();
        return services;
    }
}
