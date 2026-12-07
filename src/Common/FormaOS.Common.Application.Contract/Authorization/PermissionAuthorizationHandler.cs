namespace FormaOS.Common.Application.Shared.Authorization;
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {

        if (context.User.IsInRole("SuperUsuario"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }
        HashSet<PermissionRequirement> permissions = context.User.ObterPermissoes();

        if (permissions.Contains(requirement))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
