using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Presentation.UI.Models;
using FormaOS.Modulo.VideoTV.Presentation.UI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Dashboard;

[ViewModelDefinition]
public partial class DashboardViewModel : ViewModelBase, IAsyncDisposable
{
    private readonly ApiVideoTVServices _apiClient;
    private readonly NavigationManager _navigation;
    private readonly IJSRuntime _jsRuntime;
    private readonly HubConnection _hubConnection;
    private bool _disposed;

    [ObservableProperty]
    private bool isLoading = true;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private DateTime? lastUpdated;

    public ObservableCollection<GrupoModel> Grupos { get; } = [];
    public ObservableCollection<VideoModel> Videos { get; } = [];

    public int TotalGrupos => Grupos.Count;
    public int GruposNoAr => Grupos.Count(g => g.Video is not null);
    public int GruposAguardando => TotalGrupos - GruposNoAr;
    public int TotalVideos => Videos.Count;
    public int VideosUltimos7Dias => Videos.Count(v => NormalizeUtc(v.Data) >= DateTime.UtcNow.AddDays(-7));
    public long TotalBytes => Videos.Sum(v => v.FileSize);

    public IReadOnlyList<VideoModel> UltimosVideos =>
        Videos.OrderByDescending(v => NormalizeUtc(v.Data)).Take(6).ToList();

    public IReadOnlyList<GrupoModel> GruposOrdenados =>
        Grupos
            .OrderByDescending(g => g.Video is not null)
            .ThenBy(g => g.Nome, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public DashboardViewModel(
        ApiVideoTVServices apiClient,
        NavigationManager navigation,
        IJSRuntime jsRuntime)
    {
        _apiClient = apiClient;
        _navigation = navigation;
        _jsRuntime = jsRuntime;

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(apiClient.UrlHub)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<GrupoResponse>("ReceiveNovoGrupo", ReceiveNovoGrupo);
        _hubConnection.On<string>("ReceiveRemoverGrupo", ReceiveRemoverGrupo);
        _hubConnection.On<VideoFileResponse>("ReceiveVideo", ReceiveVideo);
        _hubConnection.On<Guid>("ReceiveRemoverVideo", ReceiveRemoverVideo);
        _hubConnection.On<string?, VideoFileResponse>("ReceiveAtualizarGrupo", ReceiveAtualizarGrupo);
        _hubConnection.On<string, VideoFileResponse>("VideoSentToGroup", UpdateGroupLastVideo);
    }

    public string UrlExibicao(Guid videoId) => _apiClient.UrlExibicao(videoId);

    public int ContarGruposComVideo(Guid videoId) =>
        Grupos.Count(g => g.Video is not null && g.Video.Id == videoId);

    public override async Task OnInitializedAsync()
    {
        await LoadDataAsync();

        try
        {
            await _hubConnection.StartAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Dashboard] Erro ao conectar ao Hub: {ex.Message}");
        }

        await base.OnInitializedAsync();
    }

    [RelayCommand]
    private async Task RecarregarDados()
    {
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task AbrirPlayer(string groupName)
    {
        if (string.IsNullOrWhiteSpace(groupName))
        {
            return;
        }

        string url = _navigation.ToAbsoluteUri($"/exibir/{groupName}").ToString();
        await _jsRuntime.InvokeVoidAsync("window.open", url, "_blank");
    }

    [RelayCommand]
    private void IrParaGerenciamento()
    {
        _navigation.NavigateTo("/gerenciamentoVideo");
    }

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        NotifyStateChanged();

        try
        {
            Task<ListaVideosFileResponse> videosTask = _apiClient.ObterVideos();
            Task<ListaGrupoResponse> gruposTask = _apiClient.ObterGrupos();

            await Task.WhenAll(videosTask, gruposTask);

            ListaVideosFileResponse? videosResponse = await videosTask;
            ListaGrupoResponse? gruposResponse = await gruposTask;

            Videos.Clear();
            if (videosResponse?.Videos is not null)
            {
                foreach (VideoFileResponse video in videosResponse.Videos)
                {
                    Videos.Add(video);
                }
            }

            Grupos.Clear();
            if (gruposResponse?.Grupos is not null)
            {
                foreach (GrupoResponse grupo in gruposResponse.Grupos)
                {
                    Grupos.Add(grupo);
                }
            }

            LastUpdated = DateTime.Now;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Dashboard] Erro ao carregar dados: {ex.Message}");
            ErrorMessage = "Não foi possível carregar os dados do painel. Verifique a conexão com a API e tente novamente.";
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    private void ReceiveNovoGrupo(GrupoResponse grupo)
    {
        if (!Grupos.Any(x => x.Nome.Equals(grupo.Nome, StringComparison.OrdinalIgnoreCase)))
        {
            Grupos.Add(grupo);
            LastUpdated = DateTime.Now;
            NotifyStateChanged();
        }
    }

    private void ReceiveRemoverGrupo(string nomeGrupo)
    {
        GrupoModel? grupo = Grupos.FirstOrDefault(x => x.Nome.Equals(nomeGrupo, StringComparison.OrdinalIgnoreCase));
        if (grupo is not null)
        {
            Grupos.Remove(grupo);
            LastUpdated = DateTime.Now;
            NotifyStateChanged();
        }
    }

    private void ReceiveVideo(VideoFileResponse video)
    {
        if (!Videos.Any(x => x.Id == video.Id))
        {
            Videos.Add(video);
            LastUpdated = DateTime.Now;
            NotifyStateChanged();
        }
    }

    private void ReceiveRemoverVideo(Guid videoId)
    {
        VideoModel? video = Videos.FirstOrDefault(x => x.Id == videoId);
        if (video is not null)
        {
            Videos.Remove(video);
        }

        foreach (GrupoModel grupo in Grupos.Where(g => g.Video is not null && g.Video.Id == videoId))
        {
            grupo.Video = null;
        }

        LastUpdated = DateTime.Now;
        NotifyStateChanged();
    }

    private void ReceiveAtualizarGrupo(string? grupoNome, VideoFileResponse response)
    {
        if (grupoNome is not null)
        {
            UpdateGroupLastVideo(grupoNome, response);
            return;
        }

        foreach (GrupoModel grupo in Grupos)
        {
            grupo.Video = response;
        }

        LastUpdated = DateTime.Now;
        NotifyStateChanged();
    }

    private void UpdateGroupLastVideo(string groupName, VideoFileResponse response)
    {
        GrupoModel? grupo = Grupos.FirstOrDefault(g => g.Nome.Equals(groupName, StringComparison.OrdinalIgnoreCase));
        if (grupo is not null)
        {
            grupo.Video = response;
            LastUpdated = DateTime.Now;
            NotifyStateChanged();
        }
    }

    private static DateTime NormalizeUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        try
        {
            await _hubConnection.DisposeAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Dashboard] Erro ao descartar conexão com o Hub: {ex.Message}");
        }
    }
}
