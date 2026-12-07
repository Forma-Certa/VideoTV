using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOs.Modulo.VideoTV.Domain.Grupos;

namespace FormaOs.Modulo.VideoTV.Domain.Videos;
public class VideoFile : Entity
{
    public Guid Id { get; set; }
    public string NomeArquivo { get; set; } = string.Empty;
    public string CaminhoRelativo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public long Tamanho { get; set; }
    public DateTime DataCriacao { get; set; }
    public IEnumerable<Grupo> Grupos { get; set; } = new List<Grupo>();

    public string ObterCaminhoArquivo()
    {
        return $"{CaminhoRelativo}.{Tipo}";
    }
    public static VideoFile Criar(string nomeArquivo, string caminhoRelativo, string tipo, DateTime dataCriacao, long tamanho)
    {
        return new VideoFile
        {
            Id = Guid.NewGuid(),
            NomeArquivo = nomeArquivo,
            CaminhoRelativo = caminhoRelativo,
            Tamanho = tamanho,
            DataCriacao = dataCriacao,
            Tipo = tipo,

        };
    }

}
