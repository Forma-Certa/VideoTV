using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Grupos.Extensions;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.ObterGrupo;
internal sealed class ObterGrupoQueryHandler(
    IGrupoRepositorio grupoRepositorio,
    IGrupoPlaybackStateStore playbackStateStore,
    IVideoConnectionTracker connectionTracker) : IQueryHandler<ObterGrupoQuery, GrupoResponse>
{
    public async Task<Resultado<GrupoResponse>> Handle(ObterGrupoQuery request, CancellationToken cancellationToken)
    {

        Grupo grupo = await grupoRepositorio.ObterPorNomeAsync(request.nome);

        if(grupo is null)
        {
            return Resultado.Falha<GrupoResponse>(ErrosGrupo.NaoEncontrado(request.nome));
        }

        return grupo.ToGrupoResponse(playbackStateStore.IsPaused(grupo.Nome), connectionTracker.GetCount(grupo.Nome));
    }
}
