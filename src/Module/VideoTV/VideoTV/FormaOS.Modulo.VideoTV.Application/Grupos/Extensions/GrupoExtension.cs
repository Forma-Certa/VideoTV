using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Videos.Extensions;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.Extensions;
internal static class GrupoExtension
{
    public static GrupoResponse ToGrupoResponse(this Grupo grupo, bool isPaused = false, int connectedDevices = 0)
    {
        return new GrupoResponse(grupo.Nome, grupo.EmExecucao?.ToVideoResponse(), grupo.EmExecucao is not null && isPaused, connectedDevices);
    }
}
