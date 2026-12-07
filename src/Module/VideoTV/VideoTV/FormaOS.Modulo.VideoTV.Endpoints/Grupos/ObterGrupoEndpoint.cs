using FormaOS.Modulo.VideoTV.Application.Grupos.ObterGrupo;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Endpoints.Grupos;
internal sealed class ObterGrupoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/grupo/{nome}", async (string nome, ISender sender) =>
        {
            var request = new ObterGrupoQuery(nome);
            Resultado<GrupoResponse> result = await sender.Send(request);

            return result.Match(Results.Ok, ApiResultado.Problema);
        })
           .RequireAuthorization(Autorizacoes.GerenciadorTVLer);
    }
}
