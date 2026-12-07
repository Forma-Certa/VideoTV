namespace FormaOS.Modulo.VideoTV.Infrastructure;
internal sealed class ModuloConfig
{
    public string CaminhoVideos { get; init; }
    public int MaxVideoUploadSizeMB { get; init; }
    public string[] FormatosSuportados { get; init; }

}
