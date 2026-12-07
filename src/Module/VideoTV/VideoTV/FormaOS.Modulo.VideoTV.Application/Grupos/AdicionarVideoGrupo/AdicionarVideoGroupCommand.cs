using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;
public sealed record AdicionarVideoGroupCommand : AdicionarVideoAoGrupoRequest, ICommand
{
    public AdicionarVideoGroupCommand(string NomeGrupo, Guid VideoId) : base(NomeGrupo, VideoId)
    {
    }
}

