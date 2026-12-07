using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Modulo.VideoTV.Application.Services;
using Microsoft.AspNetCore.Http;

namespace FormaOS.Modulo.VideoTV.Infrastructure.Services;
internal sealed class ArquivoService : IArquivoServices
{
    private readonly ModuloConfig _configuration;

    public ArquivoService(ModuloConfig configuration)
    {
        _configuration = configuration;
    }

    public async Task<Stream> ObterExibicaoAsync(VideoFile videoFile)
    {
        string caminhoArquivo = Path.Combine(_configuration.CaminhoVideos, videoFile.ObterCaminhoArquivo());
        return await Task.Run(() =>
         {
             if (File.Exists(caminhoArquivo))
             {
                 return File.OpenRead(caminhoArquivo);
             }
             throw new FileNotFoundException($"O arquivo {videoFile.NomeArquivo} não foi encontrado.");
         });
    }
    public async Task DeletarArquivoAsync(string caminhoRelativo)
    {
        string caminhoArquivo = Path.Combine(_configuration.CaminhoVideos, caminhoRelativo);
        await Task.Run(() =>
        {
            if (File.Exists(caminhoArquivo))
            {
                File.Delete(caminhoArquivo);
                return;
            }
            throw new FileNotFoundException($"O arquivo {caminhoRelativo} não foi encontrado.");
        });
    }
    public async Task SalvarVideoAsync(VideoFile videoFile, byte[] arquivo, CancellationToken cancellationToken)
    {

        string caminho = _configuration.CaminhoVideos;
        if (!Directory.Exists(caminho))
        {
            throw new IOException("Servidor de armazenamento não encontrado");
        }
        await File.WriteAllBytesAsync(Path.Combine(caminho, videoFile.ObterCaminhoArquivo()), arquivo, cancellationToken);
    }
}
