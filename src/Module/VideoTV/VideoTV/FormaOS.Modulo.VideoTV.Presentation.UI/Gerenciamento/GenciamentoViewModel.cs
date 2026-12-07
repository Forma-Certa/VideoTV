using System.Data.Common;
using System.Globalization;
using FormaOS.Common.Presentation.UI.Pages;
using FormaOS.Common.Presentation.UI.Toast;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Presentation.UI.Models;
using FormaOS.Modulo.VideoTV.Presentation.UI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;


namespace FormaOS.Modulo.VideoTV.Presentation.UI;
[ViewModelDefinition(Key = nameof(GerenciamentoViewModel))]


public partial class GerenciamentoViewModel : ViewModelBase
{
    private readonly ApiVideoTVServices _apiClient;

    private readonly HubConnection hubConnection;
    [ObservableProperty]
    private string novoGrupo;
    [ObservableProperty]
    private VideoModel? videoSelecionado;
    public bool IsGroupSelectionDialogVisible { get; set; }

    private string SelectedGroupForControls { get; set; } = string.Empty;


    public NavigationManager Navigation { get; set; }

    public IJSRuntime JSRuntime { get; set; }


    internal ToastBuilderModel ToastBuilder = new("", "", "", "");


    [ViewParameter]
    public string? GroupName { get; set; }
    public ObservableCollection<string> Badge { get; } = [];
    public ObservableCollection<GrupoModel> Grupos { get; } = [];
    public ObservableCollection<VideoModel> Videos { get; } = [];

    public GerenciamentoViewModel(ApiVideoTVServices apiClient, NavigationManager navigation, IJSRuntime jSRuntime)
    {
        _apiClient = apiClient;
        Navigation = navigation;
        JSRuntime = jSRuntime;

        hubConnection = new HubConnectionBuilder()
           .WithUrl(apiClient.UrlHub)
           .WithAutomaticReconnect() // Adicionado: É uma boa prática ter reconexão automática aqui também.
       .Build();
        hubConnection.On<string>("ReceiveMessage", (message) =>
        {
            Console.WriteLine($"[Gerenciamento] Mensagem do Hub: {message}");
            // Opcional: Adicione uma notificação visual aqui, como um Toast.
        });

        hubConnection.On<string, VideoFileResponse>("VideoSentToGroup", UpdateGroupLastVideo);
        hubConnection.On<GrupoResponse>("ReceiveNovoGrupo", ReceiveNovoGrupo);
        hubConnection.On<string>("ReceiveRemoverGrupo", ReceiveRemoverGrupo);
        hubConnection.On<VideoFileResponse>("ReceiveVideo", ReceiveVideo);
        hubConnection.On<Guid>("ReceiveRemoverVideo", ReceiveRemoverVideo);
        hubConnection.On<string?, VideoFileResponse>("ReceiveAtualizarGrupo", ReceiveAtualizarGrupo);

    }

    public string UrlExibicao(Guid videoId) => _apiClient.UrlExibicao(videoId);

    private void ReceiveAtualizarGrupo(string? grupoNome, VideoFileResponse response)
    {
        if (grupoNome is not null)
        {

            GrupoModel grupo = Grupos.FirstOrDefault(x => x.Nome.Equals(grupoNome, StringComparison.OrdinalIgnoreCase));


            if (grupo is not null)
            {

                grupo.Video = null;
                NotifyStateChanged();
                grupo.Video = response;
                NotifyStateChanged();

            }
            return;
        }

        foreach (GrupoModel grupo in Grupos)
        {
            grupo.Video = null;
            NotifyStateChanged();
            grupo.Video = response;
            NotifyStateChanged();
        }

    }



    public async override Task OnInitializedAsync()
    {

        await LoadVideo();

        try
        {
            await hubConnection.StartAsync();

            await hubConnection.SendAsync("GetActiveGroups");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Gerenciamento] Erro ao iniciar conexão com o Hub: {ex.Message}");
            // Opcional: Mostrar um erro para o usuário
        }
        await base.OnInitializedAsync();

    }

    private async Task LoadVideo()
    {
        Grupos.Clear();
        Videos.Clear();
        ListaVideosFileResponse? result = await _apiClient.ObterVideos();
        ListaGrupoResponse? grupoResponse = await _apiClient.ObterGrupos();
        if (result is not null)
        {
            foreach (VideoFileResponse video in result.Videos)
            {
                Videos.Add(video);

            }
        }
        if (grupoResponse is not null)
        {
            foreach (GrupoResponse grupo in grupoResponse.Grupos)
            {
                GrupoModel grupoModel = grupo;
                Grupos.Add(grupoModel);
                if (grupoModel.Video is not null)
                {
                    grupoModel.PropertyChanged += (x, y) => OnPropertyChanged("Grupo");

                }
            }
        }
        NotifyStateChanged();

    }
    #region Commands
    [RelayCommand]
    private async Task AdicionarGrupo()
    {
        if (!string.IsNullOrWhiteSpace(NovoGrupo))
        {
            CriarGrupoRequest request = new(NovoGrupo.Trim().ToLowerInvariant());

            await _apiClient.CriarGrupo(request);
            NovoGrupo = string.Empty;

            ToastBuilder = new("Sucesso!",
                        $"Sua sessão foi criada !!", "e-circle-check", "e-toast-success");

            NotifyStateChanged();
        }
    }

    [RelayCommand]
    private async Task RemoveGrupo(string nomeGrupo)
    {
        await hubConnection.SendAsync("SendRedirecionaVideoGrupo", nomeGrupo);
        await _apiClient.DeletarGrupo(nomeGrupo);

        ToastBuilder = new("Sucesso!",
                      $"Seu Grupo {NovoGrupo} foi removido e desconectado !!", "e-circle-check", "e-toast-success");

        NotifyStateChanged();


    }


    [RelayCommand]
    private async Task ImportarVideos(IEnumerable<IBrowserFile> arquivos)
    {
        try
        {
            foreach (IBrowserFile file in arquivos)
            {

                var memoryStream = new MemoryStream();

                await file.OpenReadStream(104857600).CopyToAsync(memoryStream);
                byte[] fileBytes = memoryStream.ToArray();


                var request = new ImportarVideoRequest(
                    file.Name,
                    file.ContentType.Substring(file.ContentType.IndexOf('/') + 1),
                    fileBytes
                 );

                await _apiClient.ImportarVideo(request);

            }


        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro durante a importação do vídeo: {ex.Message}");

        }
        finally
        {
            NotifyStateChanged();
        }
    }

    [RelayCommand]
    private async Task DeletarVideo(Guid videoId)
    {
        await _apiClient.DeletarVideo(videoId);
        
    }
    [RelayCommand]

    public void AbrirDialogo(VideoModel video)
    {
        VideoSelecionado = video;
        IsGroupSelectionDialogVisible = true;
    }


    [RelayCommand]
    private async Task EnviarVideoGrupo(string grupoNome)
    {
        if (VideoSelecionado is not null)
        {
            await _apiClient.EnviarVideoGrupo(grupoNome, VideoSelecionado.Id);
        }
        FecharDialogo();
        Badge.Add(grupoNome);
    }


    [RelayCommand]

    public async Task EnviarVideoParaTodos(Guid video)
    {
        await _apiClient.EnviarVideoParaTodos(video);

        ToastBuilder = new("Sucesso!",
                      $"Ao enviar este video para todos !!", "e-circle-check", "e-toast-info");

        NotifyStateChanged();
    }

    [RelayCommand]
    public void FecharDialogo()
    {
        IsGroupSelectionDialogVisible = false;
        VideoSelecionado = null;
    }


    #endregion



    public void UpdateGroupLastVideo(string groupName, VideoFileResponse videoPath)
    {
        GrupoModel group = Grupos.FirstOrDefault(g => g.Nome.Equals(groupName, StringComparison.OrdinalIgnoreCase));
        if (group != null)
        {
            group.Video = videoPath;
            //group.LastVideoPath = $"https://localhost:5001/{videoPath}"
            NotifyStateChanged();
            Console.WriteLine($"[Gerenciamento] Último vídeo do grupo '{groupName}' atualizado para: {videoPath}");
        }
    }

    [RelayCommand]

    private void UpdateAllGroupsLastVideo(VideoFileResponse videoPath)
    {
        foreach (GrupoModel group in Grupos)
        {
            group.Video = videoPath;
            //group.LastVideoPath = $"https://localhost:5001/{videoPath}"
        }
        NotifyStateChanged();
        Console.WriteLine($"[Gerenciamento] Último vídeo de TODOS os grupos atualizado para: {videoPath}");
    }




    [RelayCommand]
    public async Task OpenPlayerLink(string groupName)
    {
        if (!string.IsNullOrWhiteSpace(groupName))
        {
            string url = Navigation.ToAbsoluteUri($"/exibir/{groupName}").ToString();
            await JSRuntime.InvokeVoidAsync("window.open", url, "_blank");
            Console.WriteLine($"Abrindo player para o grupo: {groupName}");
        }
    }

    [RelayCommand]

    public async Task PausePlayVideoForGroup(string groupName) // Renomeado e agora recebe groupName
    {
        if (hubConnection is not null && hubConnection.State == HubConnectionState.Connected)
        {
            await hubConnection.SendAsync("SendPauseVideoGrupo", groupName); // Chama o método do Hub específico para o grupo
            Console.WriteLine($"[Gerenciamento] Comando de Pausar/Play enviado para o grupo '{groupName}'.");

        }
    }

    [RelayCommand]

    public async Task RestartVideoForGroup(string groupName) // Renomeado e agora recebe groupName
    {
        if (hubConnection is not null && hubConnection.State == HubConnectionState.Connected)
        {
            await hubConnection.SendAsync("SendRestartVideoInGroup", groupName); // Chama o método do Hub específico para o grupo
            Console.WriteLine($"[Gerenciamento] Comando de Reiniciar enviado para o grupo '{groupName}'.");
        }
    }

    #region Receives Signal
    private void ReceiveNovoGrupo(GrupoResponse grupo)
    {
        Grupos.Add(grupo);
        NotifyStateChanged();
    }
    private void ReceiveRemoverGrupo(string nomeGrupo)
    {
        GrupoModel grupo = Grupos.FirstOrDefault(x => x.Nome.Equals(nomeGrupo, StringComparison.OrdinalIgnoreCase));
        if (grupo is not null)
        {
            Grupos.Remove(grupo);

        }
        NotifyStateChanged();
    }
    private void ReceiveVideo(VideoFileResponse video)
    {
        Videos.Add(video);
        NotifyStateChanged();
    }
    private void ReceiveRemoverVideo(Guid videoId)
    {
        VideoModel video = Videos.FirstOrDefault(x => x.Id == videoId);
        if (video is not null)
        {
            Videos.Remove(video);

        }
        NotifyStateChanged();

    }

    #endregion


    public async ValueTask DisposeAsync()
    {
        if (hubConnection is not null)
        {
            try
            {
                await hubConnection.DisposeAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado ao descartar o HubConnection: {ex.Message}");
            }
        }
    }

}
