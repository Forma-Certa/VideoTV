using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Hubs;
public interface IVideoHub
{
    Task ReceiveVideo(VideoFileResponse path);
    Task ReceiveRemoverVideo(Guid id);
    Task ReceiveVideoGrupo(VideoFileResponse path);
    Task ReceiveNovoGrupo(GrupoResponse group);
    Task ReceiveRemoverGrupo(string nomeGrupo);
    Task ReceiveMessage(string message);
    Task ReceiveLastVideoPathForGroup(string group, string path);
    Task ReceivePauseVideo();
    Task ReceivePauseStateChanged(string nomeGrupo, bool isPaused);
    Task ReceiveConnectedCountChanged(string nomeGrupo, int connectedCount);
    Task ReceiveRestartVideo();
    Task ReceiveRedirecionar();
    Task ReceiveAtualizarGrupo(string? grupoNome, VideoFileResponse video);

    Task ReceiveAtualizarRemoverVideo();
}
