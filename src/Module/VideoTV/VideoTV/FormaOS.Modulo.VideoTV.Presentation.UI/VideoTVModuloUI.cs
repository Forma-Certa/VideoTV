using FormaOS.Modulo.VideoTV.Presentation.UI.Services;

namespace FormaOS.Modulo.VideoTV.Presentation.UI;
public static class VideoTVModuloUI
{
    public static IServiceCollection AddVideoTVModuloUI(this IServiceCollection services)
    {
        services.AddTransient<ApiVideoTVServices>();
        services.AddTransient<INavigationService, NavigationServices>();
        services.AddMvvm(options =>
        {
            options.ParameterResolutionMode = ParameterResolutionMode.ViewAndViewModel;
        });
        return services;
    }
}
