using FormaOS.Common.Application.Shared.Authorization;

namespace FormaOS.Common.Application.Shared.Authentication;
public static class ClaimsPrincipalExtensions
{
    public static Guid ObterUsuarioId(this ClaimsPrincipal? principal)
    {
        string? userId = principal?.FindFirst(CustomClaims.Sub)?.Value;
        return Guid.TryParse(userId, out Guid parsedUserId) ? parsedUserId : throw new FormaOSException("Identificador do usuário indisponível ");

    }
    public static string ObterIdentificadorId(this ClaimsPrincipal? principal)
    {
        return principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
            throw new FormaOSException("Identidade do usuário indisponível");
    }
    public static HashSet<PermissionRequirement> ObterPermissoes(this ClaimsPrincipal? principal)
    {
        IEnumerable<Claim> claims = principal?.FindAll(CustomClaims.Permission) ??
            throw new FormaOSException("Permissões indisponíveis");
        return claims.Select(x => new PermissionRequirement(x.Value)).ToHashSet();
    }
}
