using FormaOs.Modulo.VideoTV.Domain.Base;
using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOs.Modulo.VideoTV.Domain.Grupos;
public interface IGrupoRepositorio
{
    Task<Grupo> ObterPorNomeAsync(string nome);
    Task<IEnumerable<Grupo>> ObterTodosAsync();
    void Deletar(Grupo grupo);
    void Adicionar(Grupo grupo);
    Task<Grupo> AdicionarVideoAoGrupo(string nomeGrupo, Guid videoId);

    Task<VideoFile> AdicionarVideoParaTodosGrupos(Guid videoId);
}

