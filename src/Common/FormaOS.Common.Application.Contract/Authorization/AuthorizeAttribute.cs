namespace FormaOS.Common.Application.Shared.Authorization;
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class AuthorizeAttribute : Microsoft.AspNetCore.Authorization.AuthorizeAttribute
{
    public AuthorizeAttribute() { }

    public AuthorizeAttribute(string policy) : base(policy)
    {
        Permissions = new PermissionRequirement(policy);
    }
    public AuthorizeAttribute(PermissionRequirement permission)
    {
        Permissions = permission;
    }

    public PermissionRequirement Permissions
    {
        get => !string.IsNullOrEmpty(Policy) ?
                new PermissionRequirement(Policy) : null;

        set => Policy = value.ToString();
    }
}
