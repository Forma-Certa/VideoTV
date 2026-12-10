using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using FormaOS.Modulo.VideoTV.Application.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;
internal sealed class DeletarGrupoCommandHandler(IGrupoRepositorio grupoRepositorio,
                                                 IUnitOfWork unitOfWork,
                                                 IHubContext<VideoHub, IVideoHub> hubContext,
                                                 IGrupoPlaybackStateStore playbackStateStore,
                                                 ILogger<DeletarGrupoCommandHandler> logger) : ICommandHandler<DeletarGrupoCommand>
{
    public async Task<Resultado> Handle(DeletarGrupoCommand request, CancellationToken cancellationToken)
    {
        Grupo grupo = await grupoRepositorio.ObterPorNomeAsync(request.Nome);

        if (grupo == null)
        {
            return Resultado.Falha(ErrosGrupo.NaoEncontrado(request.Nome));
        }

        try
        {
            grupoRepositorio.Deletar(grupo);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            playbackStateStore.Remove(grupo.Nome);
            await hubContext.Clients.All.ReceiveRemoverGrupo(grupo.Nome);
            await hubContext.Clients.Group(grupo.Nome).ReceiveAtualizarRemoverVideo();
            logger.LogInformation("Grupo '{Nome}' Removido.", grupo.Nome);
        }
        catch (Exception)
        {
            return Resultado.Falha(ErrosGrupo.Conflito(grupo.Nome));
        }
        return Resultado.Sucesso();
    }

}

