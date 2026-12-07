namespace FormaOS.Common.Application.Shared.Authorization;
public sealed record PermissoesIdentityResponse
{
    public PermissoesIdentityResponse()
    {

    }
    public PermissoesIdentityResponse(Guid userId)
    {
        UserId = userId;

    }
    public PermissoesIdentityResponse(Guid userId, HashSet<string> permissions) : this(userId)
    {
        Permissions = permissions;
    }
    public Guid UserId { get; init; }
    public HashSet<string> Permissions { get; set; } = [];
    public HashSet<string> Roles { get; set; } = [];
}
