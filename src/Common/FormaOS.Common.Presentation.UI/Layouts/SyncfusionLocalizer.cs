using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Threading.Tasks;
using FormaOS.Common.Presentation.UI.Resources;
using Syncfusion.Blazor;
namespace FormaOS.Common.Presentation.UI.Layouts;

internal sealed class SyncfusionLocalizer : ISyncfusionStringLocalizer
{


    // To get the locale key from mapped resources file
    public string? GetText(string key) =>
        ResourceManager!.GetString(key, System.Globalization.CultureInfo.CurrentUICulture);

    // To access the resource file and get the exact value for locale key

    public ResourceManager ResourceManager => SfResources.ResourceManager;


}
