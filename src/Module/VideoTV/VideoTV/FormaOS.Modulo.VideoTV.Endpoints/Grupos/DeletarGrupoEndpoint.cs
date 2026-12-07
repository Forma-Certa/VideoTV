using FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class DeletarGrupoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("grupo/{nome}", async (string nome, ISender sender) =>
        {
            Resultado result = await sender.Send(new DeletarGrupoCommand(nome));
            return result.Match(() => Results.Ok(), ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
    }


}
