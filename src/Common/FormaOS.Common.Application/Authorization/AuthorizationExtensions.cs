using Microsoft.AspNetCore.Builder;
using AuthorizeAttribute = FormaOS.Common.Application.Shared.Authorization.AuthorizeAttribute;

namespace FormaOS.Common.Application.Authorization;
public static class AuthorizationExtensions
{
    public static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
        return services;

    }
}
public static class CustomAuthorizationEndpointConventionBuilderExtensions
{

    public static TBuilder RequireAuthorization<TBuilder>(this TBuilder builder, params PermissionRequirement[] features)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.Add(endpointBuilder =>
        {
            foreach (PermissionRequirement feature in features)
            {

                endpointBuilder.Metadata.Add(
                new AuthorizeAttribute(feature));
            }
        });
        return builder;
    }
}
