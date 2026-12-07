using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Application.Videos.ObterVideo;
namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class ObterVideoEndpoint : EndpointBase
{

    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/video", async (ISender sender) =>
        {
            var request = new ObterVideosQuery();
            Resultado<ListaVideosFileResponse> result = await sender.Send(request);

            return result.Match(Results.Ok, ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
    }
}
