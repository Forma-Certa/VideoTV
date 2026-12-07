using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Videos.Extensions;
internal static class VideoExtension
{
    public static VideoFileResponse ToVideoResponse(this VideoFile video) =>
        new VideoFileResponse(video.Id, video.NomeArquivo, video.Tipo, video.Tamanho, video.DataCriacao);
}
