using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;

namespace FormaOS.Modulo.VideoTV.Endpoints.Grupos;
internal sealed class AtualizarVideoGrupoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app) =>
        app.MapPut("grupo", async (AdicionarVideoGroupCommand request, ISender sender) =>
        {
            Resultado result = await sender.Send(request);

            return result.Match(Results.NoContent, ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
}
