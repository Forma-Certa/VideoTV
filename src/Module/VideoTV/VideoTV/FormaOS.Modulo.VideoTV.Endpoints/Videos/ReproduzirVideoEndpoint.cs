using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Application.Videos.ReproduzirVideo;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class ReproduzirVideoEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("exibir/{id}", async (Guid id, ISender sender) =>
        {
            Resultado<ReproduzirVideoResponse> result = await sender.Send(new ReproduzirVideoQuery(id));

            if (result.BemSucedido)
            {
                return Results.File(result.Valor.video, contentType: $"video/{result.Valor.Tipo}", fileDownloadName: $"{result.Valor.Nome}.{result.Valor.Tipo}", enableRangeProcessing: true);
            }
            return result.Match(Results.Ok, ApiResultado.Problema);
        });
    }
}
