using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.AdicionarVideoParaTodosGrupos;
public sealed record AdicionarVideoParaTodosGruposCommand : AdicionarVideoParaTodosGruposRequest, ICommand
{
    public AdicionarVideoParaTodosGruposCommand(Guid VideoId) : base(VideoId)
    {
    }
}

