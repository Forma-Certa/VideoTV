using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormaOS.Modulo.VideoTV.Application.Share.Videos;
public sealed record VideoFileResponse(Guid Id, string NomeArquivo, string Tipo, long Tamanho, DateTime DataVideo)
{

}
