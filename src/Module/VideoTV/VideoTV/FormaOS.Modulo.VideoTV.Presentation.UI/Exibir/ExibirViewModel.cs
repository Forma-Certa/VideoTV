using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Presentation.UI.Models;
using FormaOS.Modulo.VideoTV.Presentation.UI.Services;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Exibir;
[ViewModelDefinition(Key = nameof(ExibirViewModel))]
public partial class ExibirViewModel : ViewModelBase, IAsyncDisposable
{
    protected readonly ApiVideoTVServices _apiClient;

    private HubConnection hubConnection;

    public NavigationManager Navigation { get; set; }
    [ObservableProperty]
    private GrupoModel ? grupo;

    [Inject]
    public IJSRuntime JS { get; set; }

    public IJSObjectReference? Module { get; set; }


    [ViewParameter]
    public string? GroupName { get; set; } = string.Empty;

    public ElementReference videoPlayer { get; set; }





    public ExibirViewModel(ApiVideoTVServices apiClient, NavigationManager navigation, IJSRuntime jSRuntime)
    {
        _apiClient = apiClient;
        Navigation = navigation;
        JS = jSRuntime;

    }
    #region Inicializacao
    public async override Task OnInitializedAsync()
    {
        UriBuilder uriBuilder = new(_apiClient.UrlHub);
        NameValueCollection parametros = HttpUtility.ParseQueryString(uriBuilder.Query);
        parametros.Add("grupo", GroupName);
        uriBuilder.Query = parametros.ToString();
        hubConnection = new HubConnectionBuilder()
           .WithUrl(uriBuilder.Uri)
           .WithAutomaticReconnect()
           .Build();
       
        hubConnection!.On<VideoFileResponse>("ReceiveVideoGrupo", ReceiveVideoGrupo);
        hubConnection!.On("ReceivePauseVideo", ReceivePauseVideo);
        hubConnection!.On("ReceiveRestartVideo", ReceiveRestartVideo);

        hubConnection!.On("ReceiveRedirecionar", ReceiveRedirecionar);
        hubConnection!.On("ReceiveAtualizarRemoverVideo", ReceiveAtualizarRemoverVideo);


        if (GroupName is not null)
        {
            Grupo = await _apiClient.ObterGrupoPorId(GroupName);

            await PlayVideo();

        }
        await base.OnInitializedAsync();
    }

    private async Task ReceiveAtualizarRemoverVideo() 
    
    { 
        Grupo!.Video = null;
        NotifyStateChanged();
        Grupo = null;
        await hubConnection.StopAsync();
        NotifyStateChanged();
    }

    public async override Task OnAfterRenderAsync(bool firstRender)
    {

        if (firstRender)
        {
            Console.WriteLine($"🔄 Iniciando /exibir. Grupo: {(string.IsNullOrEmpty(GroupName) ? "Nenhum" : GroupName)}");
            Module = await JS.InvokeAsync<IJSObjectReference>("import", Navigation.ToAbsoluteUri("_content/FormaOS.Modulo.VideoTV.Presentation.UI/js/moveplayer.js").ToString());
            await hubConnection!.StartAsync();
            if (!string.IsNullOrEmpty(GroupName))
            {
                await hubConnection.SendAsync("AddToGroup", GroupName);
                //await hubConnection.SendAsync("GetLastVideoPath", GroupName); // Pede o último vídeo para o grupo
            }
            else
            {
                // Se não há grupo, ele pede o último vídeo global (para o caso de transmissões para todos)
                //await hubConnection.SendAsync("GetLastVideoPath")
            }
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion
    private async Task PlayVideo()
    {
        if (Grupo?.Video is not null)
        {
            string url = _apiClient.UrlExibicao(Grupo.Video.Id);
            if (Module != null && videoPlayer.Id != null)
            {
                await Module.InvokeVoidAsync("loadMovie", url, videoPlayer);
            }
        }
        NotifyStateChanged();
    }

    public async Task ReceiveRedirecionar()
    {
      string url = Navigation.ToAbsoluteUri($"/").ToString();
      await JS.InvokeVoidAsync("window.open", url, "_self");
    }

    private async Task ReceiveVideoGrupo(VideoFileResponse videoFile)
    {
        Console.WriteLine($"🎥 [EXIBIR] Vídeo recebido via SignalR: {videoFile.NomeArquivo}");
        if (Grupo is not null)
        {
            Grupo.Video = videoFile;
            await PlayVideo();
        }
        
    }


    private async Task ReceivePauseVideo()
    {
        if (Module != null && videoPlayer.Id != null)
        {
            await Module.InvokeVoidAsync("togglePlayPause", videoPlayer);
        }
        NotifyStateChanged();
    }

    private async Task ReceiveRestartVideo()
    {

        if (Module != null && videoPlayer.Id != null)
        {
            await Module.InvokeVoidAsync("restartVideo", videoPlayer);
        }
        NotifyStateChanged();
    }

    public async ValueTask DisposeAsync()
    {
        if (hubConnection is not null)
        {
            try
            {
                if (!string.IsNullOrEmpty(GroupName))
                {
                    await hubConnection.SendAsync("RemoveFromGroup", GroupName);
                    Console.WriteLine($"Player saiu do grupo: {GroupName}");
                }
                await hubConnection.DisposeAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado ao descartar o HubConnection: {ex.Message}");
            }
        }
    }

}
