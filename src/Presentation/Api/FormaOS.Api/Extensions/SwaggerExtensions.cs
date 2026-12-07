using Microsoft.OpenApi.Models;

namespace FormaOS.Api.Extensions;

internal static class SwaggerExtensions
{
    internal static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "VideoTV API",
                Version = "v1",
                Description = "Módulo VideoTV (FormaOS) executando de forma independente, sem login."
            });
        });

        return services;
    }
}
