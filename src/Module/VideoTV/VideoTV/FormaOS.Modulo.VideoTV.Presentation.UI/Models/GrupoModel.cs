using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Models;
public partial class GrupoModel : ObservableObject
{
    [ObservableProperty]
    private string nome;
    [ObservableProperty]
    private VideoModel? video;

    public static implicit operator GrupoModel(GrupoResponse grupoResponse)
    {
        var grupo = new GrupoModel { Nome = grupoResponse.Nome };
        if (grupoResponse.Video is not null)
        {
            grupo.Video = grupoResponse.Video;
        }
        return grupo;
    }
}

