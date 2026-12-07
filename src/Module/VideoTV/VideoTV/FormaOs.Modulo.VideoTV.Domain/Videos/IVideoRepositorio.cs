using FormaOs.Modulo.VideoTV.Domain.Base;
using FormaOs.Modulo.VideoTV.Domain.Grupos;

namespace FormaOs.Modulo.VideoTV.Domain.Videos;
public interface IVideoRepositorio : IRepositorioBase<VideoFile>
{
    Task DeletarAsync(Guid id);
}