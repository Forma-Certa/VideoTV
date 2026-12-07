using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;

namespace FormaOS.Common.Presentation.UI.Authorization;

internal sealed class TokenClientHandler : DelegatingHandler
{
    private readonly NavigationManager _navigationManager;

    public static string? Token { get; set; }
    public TokenClientHandler(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }
    protected async override Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request,
    CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(Token))
        {

            request.Headers.Authorization =
                      new AuthenticationHeaderValue("bearer", Token);
        }

        try
        {
            HttpResponseMessage result = await base.SendAsync(request, cancellationToken);

            if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                Token = null;

                _navigationManager.NavigateTo("login");
            }
            return result;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }



    }
}
