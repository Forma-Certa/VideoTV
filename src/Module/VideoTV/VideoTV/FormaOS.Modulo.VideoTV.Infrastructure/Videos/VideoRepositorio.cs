using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Videos;
internal sealed class VideoRepositorio : RepositorioBase<VideoFile>, IVideoRepositorio
{
    public VideoRepositorio(VideoTVDbContext context) : base(context)
    {
    }

    public async Task DeletarAsync(Guid id)
    {
        VideoFile? video = await _context.FindAsync<VideoFile>(id);
        if (video is not null)
        {
            _context.Videos.Remove(video);
        }

    }
}
