using FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class CriarGrupoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("grupo", async (AdicionarGroupCommand request, ISender sender) =>
        {
            Resultado result = await sender.Send(request);

            return result.Match(Results.Created, ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
    }
}
