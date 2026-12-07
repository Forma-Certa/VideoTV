using FormaOS.Modulo.VideoTV.Application.Grupos.ObterGrupo;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Endpoints.Grupos;
internal sealed class ObterListaGruposEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/grupo", async (ISender sender) =>
        {
            var request = new ObterGruposQuery();
            Resultado<ListaGrupoResponse> result = await sender.Send(request);

            return result.Match(Results.Ok, ApiResultado.Problema);
        })
           .RequireAuthorization(Autorizacoes.GerenciadorTVLer);
    }
}
