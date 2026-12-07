using FormaOS.Common.Presentation.UI.Authorization;
using FormaOS.Common.Presentation.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace FormaOS.Common.Presentation.UI.Builder;

internal static class HttpClientExtension
{

    public static IServiceCollection AddHttpClientServices(this IServiceCollection services, Uri backendUrl)
    {
        services.AddScoped<TokenClientHandler>();
        services
             .AddHttpClient<ApiModuloClientBase>(options =>
             {
                 options.BaseAddress = backendUrl;
             })
             .AddHttpMessageHandler<TokenClientHandler>()
             .AddStandardResilienceHandler(options =>
             {
                 // O upload de vídeo é um POST grande; os tempos padrão (10s por tentativa) são curtos demais.
                 options.AttemptTimeout.Timeout = TimeSpan.FromMinutes(5);
                 options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(10);
                 options.CircuitBreaker.SamplingDuration = TimeSpan.FromMinutes(10);
                 options.Retry.DisableForUnsafeHttpMethods();
             });
        return services;
    }
}
