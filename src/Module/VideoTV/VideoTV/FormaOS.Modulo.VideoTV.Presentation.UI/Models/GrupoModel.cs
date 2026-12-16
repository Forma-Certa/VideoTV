using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Models;
public partial class GrupoModel : ObservableObject
{
    [ObservableProperty]
    private string nome;
    [ObservableProperty]
    private VideoModel? video;
    [ObservableProperty]
    private bool isPaused;
    [ObservableProperty]
    private int connectedDevices;

    public static implicit operator GrupoModel(GrupoResponse grupoResponse)
    {
        var grupo = new GrupoModel
        {
            Nome = grupoResponse.Nome,
            IsPaused = grupoResponse.Video is not null && (grupoResponse.IsPaused ?? false),
            ConnectedDevices = grupoResponse.ConnectedDevices
        };
        if (grupoResponse.Video is not null)
        {
            grupo.Video = grupoResponse.Video;
        }
        return grupo;
    }
}

