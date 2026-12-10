
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Videos.Extensions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;
public sealed class AdicionarVideoGroupCommandHandler(IGrupoRepositorio grupoRepositorio,
                                                 IUnitOfWork unitOfWork,
                                                 IHubContext<VideoHub, IVideoHub> hubContext,
                                                 IGrupoPlaybackStateStore playbackStateStore,
                                                 ILogger<AdicionarVideoGroupCommandHandler> logger) : ICommandHandler<AdicionarVideoGroupCommand>
{
    public async Task<Resultado> Handle(AdicionarVideoGroupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Grupo grupo = await grupoRepositorio.AdicionarVideoAoGrupo(request.NomeGrupo, request.VideoId);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            playbackStateStore.SetPaused(grupo.Nome, false);
            await hubContext.Clients.Group(grupo.Nome).ReceiveVideoGrupo(grupo.EmExecucao!.ToVideoResponse());
            await hubContext.Clients.All.ReceiveAtualizarGrupo(grupo.Nome, grupo.EmExecucao!.ToVideoResponse());
            logger.LogInformation("Video '{Nome}' adicionado ao Grupo {Grupo}", grupo.EmExecucao!.NomeArquivo, grupo.Nome);
            return Resultado.Sucesso();

        }
        catch (Exception)
        {
            return Resultado.Falha(ErrosGrupo.EmExecucao());
        }
    }
}

