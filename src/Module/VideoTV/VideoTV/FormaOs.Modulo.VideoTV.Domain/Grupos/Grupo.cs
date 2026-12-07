using FormaOs.Modulo.VideoTV.Domain.Videos;

namespace FormaOs.Modulo.VideoTV.Domain.Grupos;
public class Grupo : Entity
{
    public string Nome { get; set; }
    public Guid? VideoId { get; set; }
    public VideoFile? EmExecucao { get; set; }

    public static Grupo Criar(string nome)
    {

        var grupo = new Grupo
        {
            Nome = nome
        };

        grupo.Disparar(new GrupoCriadoDomainEvent(nome));
        return grupo;
    }
}
