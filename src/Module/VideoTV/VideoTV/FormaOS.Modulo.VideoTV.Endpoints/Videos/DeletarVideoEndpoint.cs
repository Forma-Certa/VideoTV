using FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class DeletarVideoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("video/{id}", async (Guid id, ISender sender) =>
        {
            Resultado result = await sender.Send(new DeletarVideoCommand(id));
            return result.Match(() => Results.Ok(), ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
    }


}
