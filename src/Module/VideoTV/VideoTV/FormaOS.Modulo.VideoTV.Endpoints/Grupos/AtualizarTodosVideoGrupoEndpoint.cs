using FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarVideoParaTodosGrupos;

namespace FormaOS.Modulo.VideoTV.Endpoints.Grupos;
internal sealed class AtualizarTodosVideoGrupoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPut("grupo/todos", async (AdicionarVideoParaTodosGruposCommand request, ISender sender) =>
        {
            Resultado result = await sender.Send(request);

            return result.Match(Results.NoContent, ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
}
