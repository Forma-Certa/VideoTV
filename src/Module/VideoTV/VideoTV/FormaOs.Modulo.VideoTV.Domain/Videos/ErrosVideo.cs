namespace FormaOs.Modulo.VideoTV.Domain.Videos;
public static class ErrosVideo
{
    public static Erro VideoNaoEncontrado(Guid nomeVideo) =>
        Erro.NaoEncontrado("Video.NaoEncontrado", $"O Video {nomeVideo} não foi encontrado.");

    public static Erro VideoBD(string nomeVideo) =>
       Erro.Conflito("Video.VideoBD", $"Não foi possível salvar o video {nomeVideo} no banco de dados.");
    public static Erro PastaVideoNaoEncontrado(string nomeVideo) =>
         Erro.NaoEncontrado("Video.PastaVideoNaoEncontrado", $"A Pasta Video {nomeVideo} não foi encontrada.");
    public static Erro ExcluirVideo(string nomeVideo, string erro) => Erro.Falha("Video.ExcluiVideo", $"não foi possível excluir arquivo de video {nomeVideo}\n Erro:{erro}.");

    public static Erro FormatoInvalido(string nomeVideo) => Erro.Conflito("Video.FormatoInvalido", $"Arquivo com {nomeVideo} formatato invalido");
}
