namespace FormaOS.Api.Extensions;

internal static class CrossOriginExtension
{
    public const string PoliticaCors = "CorsPolicy";

    public static WebApplicationBuilder AddCrossOrigin(this WebApplicationBuilder builder, IConfiguration configuration)
    {
        string[] origens = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        builder.Services.AddCors(options
            => options.AddPolicy(PoliticaCors,
                                policy => policy
                                .WithOrigins(origens)
                                .AllowAnyMethod()
                                .AllowAnyHeader()
                                .AllowCredentials()));

        return builder;
    }
}
