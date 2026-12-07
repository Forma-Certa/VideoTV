using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Grupos;
internal sealed class GrupoRepositorio : IGrupoRepositorio
{
    private readonly VideoTVDbContext _context;

    public GrupoRepositorio(VideoTVDbContext context)
    {
        _context = context;
    }

    public void Adicionar(Grupo grupo)
    {
        _context.Add(grupo);
    }

    public async Task<Grupo> AdicionarVideoAoGrupo(string nomeGrupo, Guid videoId)
    {
        Grupo grupo = await _context.Grupos.FindAsync(nomeGrupo);
        VideoFile video = await _context.Videos.FindAsync(videoId);
        if (grupo is not null && video is not null)
        {
            grupo.EmExecucao = video;
            return grupo;
        }
        throw new Exception("Grupo ou video não pode ser nulo.");
    }

    public async Task<VideoFile> AdicionarVideoParaTodosGrupos(Guid videoId)
    {
        VideoFile video = await _context.Videos.FindAsync(videoId);
        if (video is not null)
        {

            foreach (Grupo grupo in _context.Grupos)
            {
                grupo.EmExecucao = video;
            }
            return video;
        }
        throw new Exception("Video não pode ser nulo.");
    }

    public void Deletar(Grupo grupo)
    {
        _context.Remove(grupo);
    }
    public async Task<Grupo> ObterPorNomeAsync(string nome)
    {
        return await _context.Grupos.AsNoTracking().Include(x => x.EmExecucao).FirstOrDefaultAsync(x => x.Nome == nome);
    }
    public async Task<IEnumerable<Grupo>> ObterTodosAsync()
    {
        return await _context.Grupos.AsNoTracking().Include(v => v.EmExecucao).ToListAsync();
    }
}
