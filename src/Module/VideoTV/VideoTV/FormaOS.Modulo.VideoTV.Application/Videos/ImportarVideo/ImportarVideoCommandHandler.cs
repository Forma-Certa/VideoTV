using System.Globalization;
using FormaOs.Modulo.VideoTV.Domain.Videos;
using FormaOS.Common.Application.Shared.Clock;
using FormaOS.Modulo.VideoTV.Application.Hubs;
using FormaOS.Modulo.VideoTV.Application.Services;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;
using FormaOS.Modulo.VideoTV.Application.Videos.Extensions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ImportarVideo;
public sealed class ImportarVideoCommandHandler(IVideoRepositorio videoRepositorio,
                                                IUnitOfWork unitOfWork,
                                                IDateTimeProvider dateTimeProvider,
                                                IArquivoServices arquivoServices,
                                                IHubContext<VideoHub, IVideoHub> hubContext,
                                                 ILogger<ImportarVideoCommandHandler> logger) : ICommandHandler<ImportarVideoCommand>
{
    public async Task<Resultado> Handle(ImportarVideoCommand request, CancellationToken cancellationToken)
    {

        string fileExtension = Path.GetExtension(request.NomeArquivo);
        if (fileExtension != null && CultureInfo.CurrentCulture.TextInfo.ToLower(fileExtension) != ".mp4")
        {
            return Resultado.Falha<ListaVideosFileResponse>(ErrosVideo.FormatoInvalido(request.NomeArquivo));
        }

        string novoNome = Path.GetRandomFileName();
        var video = VideoFile.Criar(request.NomeArquivo, novoNome, request.TipoConteudo, dateTimeProvider.UtcNow, request.arquivo.Length);
        try
        {
            await arquivoServices.SalvarVideoAsync(video, request.arquivo, cancellationToken);

            videoRepositorio.Adicionar(video);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await hubContext.Clients.All.ReceiveVideo(video.ToVideoResponse());
            logger.LogInformation("[Hub] Enviado '{Video}' para TODOS os clientes (players).", video.NomeArquivo);
            return Resultado.Sucesso();
        }
        catch (IOException ex)
        {
            // Registrar a exceção
            return Resultado.Falha<ListaVideosFileResponse>(ErrosVideo.PastaVideoNaoEncontrado(ex.Message)); // Assumindo Resultado.Erro
        }
        catch (Exception)
        {
            return Resultado.Falha<ListaVideosFileResponse>(ErrosVideo.VideoBD(video.NomeArquivo));
        }
    }




}
