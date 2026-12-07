using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using Microsoft.AspNetCore.Http;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ReproduzirVideo;
internal sealed class ReproduzirVideoQueryHandler(IArquivoServices arquivoServices, IVideoRepositorio videoRepositorio) : IQueryHandler<ReproduzirVideoQuery, ReproduzirVideoResponse>
{
    public async Task<Resultado<ReproduzirVideoResponse>> Handle(ReproduzirVideoQuery request, CancellationToken cancellationToken)
    {
        VideoFile videoFile = await videoRepositorio.ObterPorIdAsync(request.Id);
        if (videoFile is null)
        {
            return Resultado.Falha<ReproduzirVideoResponse>(ErrosVideo.VideoNaoEncontrado(request.Id));
        }
        Stream result = await arquivoServices.ObterExibicaoAsync(videoFile);

        if (result is null)
        {
            return Resultado.Falha<ReproduzirVideoResponse>(ErrosVideo.VideoNaoEncontrado(request.Id));
        }
        var response = new ReproduzirVideoResponse(result, videoFile.Tipo, videoFile.NomeArquivo);

        return response;

    }


}
