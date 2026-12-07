using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Application.Videos.Extensions;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ObterVideo;
internal sealed class ObterVideosQueryHandler(IVideoRepositorio videoRepositorio) : IQueryHandler<ObterVideosQuery, ListaVideosFileResponse>
{
    public async Task<Resultado<ListaVideosFileResponse>> Handle(ObterVideosQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<VideoFile> videosDb = await videoRepositorio.ObterTodosAsync();
        return new ListaVideosFileResponse(videosDb.Select(x => x.ToVideoResponse()).ToArray());
    }
}
