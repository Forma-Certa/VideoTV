using Blazing.Mvvm;
using Blazored.LocalStorage;
using CommunityToolkit.Mvvm.Messaging;
using FormaOS.Common.Application.Shared.Authorization;
using FormaOS.Common.Presentation.UI.Authorization;
using FormaOS.Common.Presentation.UI.Builder;
using FormaOS.Common.Presentation.UI.Layouts;
using FormaOS.Common.Presentation.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor;
namespace FormaOS.Common.Presentation.UI;
public static class UIConfigurationExtension
{
    /// <param name="syncfusionLicenseKey">Chave de licença do Syncfusion (opcional; sem ela o componente exibe o aviso de licença).</param>
    public static IServiceCollection AddUILibs(this IServiceCollection services, string? syncfusionLicenseKey = null)
    {
        if (!string.IsNullOrWhiteSpace(syncfusionLicenseKey))
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionLicenseKey);
        }
        services.AddSyncfusionBlazor();
        services.AddScoped<INavigationService, NavigationService>();
        services.AddScoped<GenericPluginProvider<INavigationService>>();
        services.AddSingleton<ISyncfusionStringLocalizer, SyncfusionLocalizer>();

        return services;
    }

    /// <param name="backendUrl">URL base da API (ex.: http://localhost:5000/).</param>
    public static IServiceCollection AddAutorization(this IServiceCollection services, Uri backendUrl)
    {
        services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
        services.AddScoped(x => (IApiAuthenticationStateProvider)x.GetRequiredService<AuthenticationStateProvider>());
        services.AddAuthorizationCore();
        services.AddCascadingAuthenticationState();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
        services.AddBlazoredLocalStorage();
        services.AddHttpClientServices(backendUrl);
        services.AddSingleton<IMessenger>(_ => WeakReferenceMessenger.Default);
        services.AddMvvm(options =>
        {
            options.ParameterResolutionMode = ParameterResolutionMode.ViewAndViewModel;
        });


        return services;
    }
}
