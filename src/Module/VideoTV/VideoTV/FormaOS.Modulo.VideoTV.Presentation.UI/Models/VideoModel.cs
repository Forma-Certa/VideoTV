using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Share;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Models;
public partial class VideoModel : ObservableObject
{
    [ObservableProperty]
    private string fileName = string.Empty;
    [ObservableProperty]
    private Guid id;
    [ObservableProperty]
    private string type = string.Empty;

    [ObservableProperty]
    private string relativePath = string.Empty;
    [ObservableProperty]
    private long fileSize;

    [ObservableProperty]
    private DateTime data;

    public static implicit operator VideoModel(VideoFileResponse videos) =>
         new VideoModel
         {
             Id = videos.Id,
             FileName = videos.NomeArquivo,
             FileSize = videos.Tamanho,
             Type = videos.Tipo,
             Data = videos.DataVideo
         };

}


