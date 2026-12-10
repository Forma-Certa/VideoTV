using FormaOS.Modulo.VideoTV.Presentation.UI.Dashboard;
using FormaOS.Modulo.VideoTV.Presentation.UI.Services;

namespace FormaOS.Modulo.VideoTV.Presentation.UI;
public static class VideoTVModuloUI
{
    public static IServiceCollection AddVideoTVModuloUI(this IServiceCollection services)
    {
        services.AddTransient<ApiVideoTVServices>();
        services.AddScoped<GroupPlaybackStateService>();
        services.AddTransient<INavigationService, NavigationServices>();
        services.AddTransient<DashboardViewModel>();
        services.AddSingleton(new HomeDashboardRegistration(typeof(DashboardView)));
        services.AddMvvm(options =>
        {
            options.ParameterResolutionMode = ParameterResolutionMode.ViewAndViewModel;
        });
        return services;
    }
}
