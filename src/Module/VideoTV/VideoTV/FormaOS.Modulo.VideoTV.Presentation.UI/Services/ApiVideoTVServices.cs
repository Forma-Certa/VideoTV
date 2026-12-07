using FormaOS.Modulo.VideoTV.Application.Share.Grupos;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Services;
public class ApiVideoTVServices
{

    private readonly HttpClient _moduloClient;

    /// <summary>Endereço do hub SignalR do módulo (derivado da URL base da API).</summary>
    public Uri UrlHub => new(_moduloClient.BaseAddress!, $"{Tags.Grupo}/videohub");

    /// <summary>Endereço para exibir (streaming) um vídeo.</summary>
    public string UrlExibicao(Guid videoId) => new Uri(_moduloClient.BaseAddress!, $"{Tags.Grupo}/exibir/{videoId}").ToString();

    public ApiVideoTVServices(ApiModuloClientBase moduloClient)
    {
        _moduloClient = moduloClient.ModuloClient;
    }
    public async Task<HttpResponseMessage> DeletarVideo(Guid videoId)
    {
        return await _moduloClient.DeleteAsync($"{Tags.Grupo}/video/{videoId}");
    }
    public async Task<ListaVideosFileResponse> ObterVideos()
    {
        return await _moduloClient.GetFromJsonAsync<ListaVideosFileResponse>($"{Tags.Grupo}/video");
    }
    public async Task<ListaGrupoResponse> ObterGrupos()
    {
        return await _moduloClient.GetFromJsonAsync<ListaGrupoResponse>($"{Tags.Grupo}/grupo");
    }
    public async Task CriarGrupo(CriarGrupoRequest grupo)
    {
        await _moduloClient.PostAsJsonAsync($"{Tags.Grupo}/grupo", grupo);
    }

    internal async Task<HttpResponseMessage> ImportarVideo(ImportarVideoRequest request)
    {
        return await _moduloClient.PostAsJsonAsync($"{Tags.Grupo}/video", request);
    }

    internal async Task<HttpResponseMessage> DeletarGrupo(string nomeGrupo)
    {
        return await _moduloClient.DeleteAsync($"{Tags.Grupo}/grupo/{nomeGrupo}");
    }

    internal async Task<HttpResponseMessage> EnviarVideoGrupo(string grupoNome, Guid videoId)
    {
        var request = new AdicionarVideoAoGrupoRequest(grupoNome, videoId);
        return await _moduloClient.PutAsJsonAsync($"{Tags.Grupo}/grupo", request);
    }

    internal async Task<HttpResponseMessage> EnviarVideoParaTodos(Guid videoId)
    {
        var request = new AdicionarVideoParaTodosGruposRequest(videoId);
        return await _moduloClient.PutAsJsonAsync($"{Tags.Grupo}/grupo/todos", request);
    }

    internal async Task<GrupoResponse> ObterGrupoPorId(string grupoNome)
    {
        GrupoResponse response = await _moduloClient.GetFromJsonAsync<GrupoResponse>($"{Tags.Grupo}/grupo/{grupoNome}");
        return response;
    }
}
