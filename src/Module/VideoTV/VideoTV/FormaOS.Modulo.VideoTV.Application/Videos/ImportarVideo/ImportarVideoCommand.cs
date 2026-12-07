using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ImportarVideo;
public sealed record ImportarVideoCommand : ImportarVideoRequest, ICommand
{
    public ImportarVideoCommand(string NomeArquivo, string TipoConteudo, byte[] arquivo) : base(NomeArquivo, TipoConteudo, arquivo)
    {
    }
}


