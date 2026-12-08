
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Videos.Extensions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarVideoParaTodosGrupos;
public sealed class AdicionarVideoParaTodosGruposCommandHandler(IGrupoRepositorio grupoRepositorio,
                                                 IUnitOfWork unitOfWork,
                                                 IHubContext<VideoHub, IVideoHub> hubContext,
                                                 IGrupoPlaybackStateStore playbackStateStore,
                                                 ILogger<AdicionarVideoParaTodosGruposCommandHandler> logger) : ICommandHandler<AdicionarVideoParaTodosGruposCommand>
{
    public async Task<Resultado> Handle(AdicionarVideoParaTodosGruposCommand request, CancellationToken cancellationToken)
    {
        try
        {
           VideoFile video = await grupoRepositorio.AdicionarVideoParaTodosGrupos(request.VideoId);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            playbackStateStore.ClearAll();
            await hubContext.Clients.All.ReceiveVideoGrupo(video.ToVideoResponse());
            await hubContext.Clients.All.ReceiveAtualizarGrupo(null, video.ToVideoResponse());
            logger.LogInformation("Video '{Nome}' adicionado a todos os grupos", video.NomeArquivo);
            return Resultado.Sucesso();

        }
        catch (Exception)
        {
            return Resultado.Falha(ErrosGrupo.EmExecucao());
        }
    }
}

