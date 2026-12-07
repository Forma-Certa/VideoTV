using System.Globalization;
using FormaOS.App.Web;
using FormaOS.Common.Presentation.UI;
using FormaOS.Modulo.VideoTV.Presentation.UI;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL da API: wwwroot/appsettings.json (BackendUrl). Se vazia, usa a mesma origem em que o front foi servido.
string backendUrl = builder.Configuration["BackendUrl"] is { Length: > 0 } configurada
    ? configurada
    : builder.HostEnvironment.BaseAddress;
var backendUri = new Uri(backendUrl.EndsWith('/') ? backendUrl : backendUrl + "/");

ConfigureServices(builder.Services, builder.Configuration["Syncfusion:LicenseKey"], backendUri);

WebAssemblyHost host = builder.Build();

IJSRuntime jsInterop = host.Services.GetRequiredService<IJSRuntime>();
string? result = await jsInterop.InvokeAsync<string?>("cultureInfo.get");
CultureInfo culture;
if (!string.IsNullOrEmpty(result))
{
    culture = new CultureInfo(result);
}
else
{
    culture = new CultureInfo("pt-BR");
    await jsInterop.InvokeVoidAsync("cultureInfo.set", "pt-BR");
}
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

await host.RunAsync();

static void ConfigureServices(IServiceCollection services, string? syncfusionLicenseKey, Uri backendUri)
{
    services.AddUILibs(syncfusionLicenseKey);
    services.AddAutorization(backendUri);
    services.AddVideoTVModuloUI();
}
