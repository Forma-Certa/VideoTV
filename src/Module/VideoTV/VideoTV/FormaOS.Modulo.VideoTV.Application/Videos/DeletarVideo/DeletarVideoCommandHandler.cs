using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using FormaOS.Modulo.VideoTV.Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;
internal sealed class DeletarVideoCommandHandler(IArquivoServices arquivoServices,
                                                 IVideoRepositorio videoRepositorio,
                                                 IUnitOfWork unitOfWork,
                                                 IHubContext<VideoHub, IVideoHub> hubContext,
                                                 ILogger<DeletarVideoCommandHandler> logger) : ICommandHandler<DeletarVideoCommand>
{

    public async Task<Resultado> Handle(DeletarVideoCommand request, CancellationToken cancellationToken)
    {

        VideoFile video = await videoRepositorio.ObterPorIdAsync(request.Id);

        if (video == null)
        {
            return Resultado.Falha(ErrosVideo.VideoNaoEncontrado(request.Id));
        }

        try
        {
            videoRepositorio.Deletar(video);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await arquivoServices.DeletarArquivoAsync(video.ObterCaminhoArquivo());
            await hubContext.Clients.All.ReceiveRemoverVideo(video.Id);
            logger.LogInformation("[Hub]'{Video}' removido'.", video.NomeArquivo);

        }
        catch (IOException)
        {
            return Resultado.Falha(ErrosVideo.PastaVideoNaoEncontrado(video.NomeArquivo));

        }
        catch (Exception ex)
        {
            return Resultado.Falha(ErrosVideo.ExcluirVideo(video.NomeArquivo, ex.Message));
        }

        return Resultado.Sucesso();


    }

}

