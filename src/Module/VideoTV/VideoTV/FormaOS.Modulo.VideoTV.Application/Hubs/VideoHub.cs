using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;
using FormaOs.Modulo.VideoTV.Domain.Grupos;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Share;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Hubs;
public class VideoHub : Hub<IVideoHub>
{
    private readonly ILogger<VideoHub> _logger;
    private readonly IGrupoPlaybackStateStore _playbackStateStore;

    public VideoHub(ILogger<VideoHub> logger, IGrupoPlaybackStateStore playbackStateStore)
    {
        _logger = logger;
        _playbackStateStore = playbackStateStore;
    }

    public override async Task OnConnectedAsync()
    {
        // Ao conectar, a tela de gerenciamento precisa da lista completa de grupos com seus vídeos atuais
        // para exibir os cards corretos.

        string groupNameFromQuery = Context.GetHttpContext()?.Request.Query["grupo"].ToString();

        if (!string.IsNullOrEmpty(groupNameFromQuery))
        {
            // É um cliente de exibição (player)
            await Groups.AddToGroupAsync(Context.ConnectionId, groupNameFromQuery);
            _logger.LogInformation("[Hub] Cliente '{ConnectionId}' adicionado ao grupo '{Grupo}'.", Context.ConnectionId, groupNameFromQuery);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        string groupNameFromQuery = Context.GetHttpContext()?.Request.Query["group"].ToString();
        if (!string.IsNullOrEmpty(groupNameFromQuery))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupNameFromQuery);
            _logger.LogInformation("[Hub] Cliente '{ConnectionId}' removido do grupo '{Grupo}'.", Context.ConnectionId, groupNameFromQuery);
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task RemoveFromGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        await Clients.Caller.ReceiveMessage($"Você saiu do grupo: {groupName}");
        Console.WriteLine($"[Hub] Cliente {Context.ConnectionId} removido do grupo: {groupName}");
    }

    public async Task SendPausarTodosVideo()
    {
        await Clients.All.ReceivePauseVideo();
        _logger.LogInformation("[Hub] Comando Pausar/Play enviado para o todos os grupos.");
    }

    public async Task SendPauseVideoGrupo(string nomeGrupo)
    {
        bool isPaused = _playbackStateStore.TogglePause(nomeGrupo);
        await Clients.Group(nomeGrupo).ReceivePauseVideo();
        await Clients.All.ReceivePauseStateChanged(nomeGrupo, isPaused);
        _logger.LogInformation("[Hub] Comando Pausar/Play enviado para o grupo '{Grupo}' (Pausado: {IsPaused}).", nomeGrupo, isPaused);
    }

    public async Task SendRedirecionaVideoGrupo(string nomeGrupo)
    {
        await Clients.Group(nomeGrupo).ReceiveRedirecionar();
        _logger.LogInformation("[Hub] Comando Pausar/Play enviado para o grupo '{Grupo}'.", nomeGrupo);
    }



    public async Task SendRestartVideo()
    {
        _playbackStateStore.ClearAll();
        await Clients.All.ReceiveRestartVideo();
        _logger.LogInformation("[Hub] Comando Reiniciar enviado para todos os grupos.");
    }

    public async Task SendRestartVideoInGroup(string nomeGrupo)
    {
        _playbackStateStore.SetPaused(nomeGrupo, false);
        await Clients.Group(nomeGrupo).ReceiveRestartVideo();
        await Clients.All.ReceivePauseStateChanged(nomeGrupo, false);
        _logger.LogInformation("[Hub] Comando Reiniciar enviado para o grupo '{Grupo}'.", nomeGrupo);
    }

}
