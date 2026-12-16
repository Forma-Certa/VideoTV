using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Share.Grupos;
public sealed record GrupoResponse(string Nome, VideoFileResponse? Video, bool? IsPaused = null, int ConnectedDevices = 0);

