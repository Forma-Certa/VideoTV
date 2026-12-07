using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormaOS.Common.Presentation.UI.Services;
public partial class ApiModuloClientBase : IDisposable
{
    public HttpClient ModuloClient { get; }
    public ApiModuloClientBase(HttpClient httpClient)
    {
        ModuloClient = httpClient;
    }



    public void Dispose() => ModuloClient.Dispose();
}

