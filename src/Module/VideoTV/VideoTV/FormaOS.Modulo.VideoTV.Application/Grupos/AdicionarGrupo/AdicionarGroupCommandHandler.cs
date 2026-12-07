
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Grupos.Extensions;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;
public sealed class AdicionarGroupCommandHandler(IGrupoRepositorio grupoRepositorio,
                                                 IUnitOfWork unitOfWork,
                                                 IHubContext<VideoHub,
                                                 IVideoHub> hubContext,
                                                 ILogger<AdicionarGroupCommandHandler> logger) : ICommandHandler<AdicionarGroupCommand>
{
    public async Task<Resultado> Handle(AdicionarGroupCommand request, CancellationToken cancellationToken)
    {
        var grupo = Grupo.Criar(request.NomeGrupo);
        grupoRepositorio.Adicionar(grupo);
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await hubContext.Clients.All.ReceiveNovoGrupo(grupo.ToGrupoResponse());
            logger.LogInformation("Grupo '{Nome}' registrado.", grupo.Nome);
            return Resultado.Sucesso();

        }
        catch (Exception)
        {
            return Resultado.Falha(ErrosGrupo.Conflito(grupo.Nome));
        }
    }
}

