using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Services;
public interface IArquivoServices
{
    Task<Stream> ObterExibicaoAsync(VideoFile videoFile);
    Task SalvarVideoAsync(VideoFile videoFile, byte[] arquivo, CancellationToken cancellationToken);
    Task DeletarArquivoAsync(string caminhoRelativo);
}
