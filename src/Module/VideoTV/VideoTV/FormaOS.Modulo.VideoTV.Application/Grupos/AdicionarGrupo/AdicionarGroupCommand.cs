using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarGroup;
public sealed record AdicionarGroupCommand : CriarGrupoRequest, ICommand
{

    public AdicionarGroupCommand(string NomeGrupo) : base(NomeGrupo)
    {


    }


}

