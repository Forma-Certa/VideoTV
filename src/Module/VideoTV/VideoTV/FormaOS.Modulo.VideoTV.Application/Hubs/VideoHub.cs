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
    private readonly IVideoConnectionTracker _connectionTracker;

    public VideoHub(
        ILogger<VideoHub> logger,
        IGrupoPlaybackStateStore playbackStateStore,
        IVideoConnectionTracker connectionTracker)
    {
        _logger = logger;
        _playbackStateStore = playbackStateStore;
        _connectionTracker = connectionTracker;
    }

    public override async Task OnConnectedAsync()
    {
        // Ao conectar, a tela de gerenciamento precisa da lista completa de grupos com seus vídeos atuais
        // para exibir os cards corretos.

        string? groupNameFromQuery = Context.GetHttpContext()?.Request.Query["grupo"].ToString();

        if (!string.IsNullOrWhiteSpace(groupNameFromQuery))
        {
            // É um cliente de exibição (player)
            await Groups.AddToGroupAsync(Context.ConnectionId, groupNameFromQuery);
            int connectedCount = _connectionTracker.Add(Context.ConnectionId, groupNameFromQuery);
            await Clients.All.ReceiveConnectedCountChanged(groupNameFromQuery, connectedCount);
            _logger.LogInformation("[Hub] Cliente '{ConnectionId}' adicionado ao grupo '{Grupo}' ({Count} conectado(s)).", Context.ConnectionId, groupNameFromQuery, connectedCount);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        (string? grupo, int connectedCount) = _connectionTracker.Remove(Context.ConnectionId);
        if (!string.IsNullOrWhiteSpace(grupo))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, grupo);
            await Clients.All.ReceiveConnectedCountChanged(grupo, connectedCount);
            _logger.LogInformation("[Hub] Cliente '{ConnectionId}' removido do grupo '{Grupo}' ({Count} conectado(s)).", Context.ConnectionId, grupo, connectedCount);
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task RemoveFromGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        (string? grupo, int connectedCount) = _connectionTracker.Remove(Context.ConnectionId);
        if (!string.IsNullOrWhiteSpace(grupo))
        {
            await Clients.All.ReceiveConnectedCountChanged(grupo, connectedCount);
        }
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
