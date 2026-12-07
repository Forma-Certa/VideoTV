using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Videos.ImportarVideo;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class ImportarVideoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("video", async (ImportarVideoCommand request, ISender sender) =>
        {
            Resultado result = await sender.Send(request);

            return result.Match(Results.Created, ApiResultado.Problema);
        })
            .RequireAuthorization(Autorizacoes.GerenciadorTVCriar);
    }
}
