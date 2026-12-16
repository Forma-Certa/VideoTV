using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Grupos.Extensions;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.ObterGrupo;
internal sealed class ObterGruposQueryHandler(
    IGrupoRepositorio grupoRepositorio,
    IGrupoPlaybackStateStore playbackStateStore,
    IVideoConnectionTracker connectionTracker) : IQueryHandler<ObterGruposQuery, ListaGrupoResponse>
{
    public async Task<Resultado<ListaGrupoResponse>> Handle(ObterGruposQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Grupo> grupos = await grupoRepositorio.ObterTodosAsync();
        var lista = new ListaGrupoResponse(grupos
            .Select(x => x.ToGrupoResponse(playbackStateStore.IsPaused(x.Nome), connectionTracker.GetCount(x.Nome)))
            .ToArray());
        return lista;
    }
}
