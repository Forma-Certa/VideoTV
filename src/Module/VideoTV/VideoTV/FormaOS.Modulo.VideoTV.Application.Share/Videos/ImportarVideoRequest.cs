using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormaOS.Modulo.VideoTV.Application.Share.Videos;
public record ImportarVideoRequest(string NomeArquivo, string TipoConteudo, byte[] arquivo)
{

}



