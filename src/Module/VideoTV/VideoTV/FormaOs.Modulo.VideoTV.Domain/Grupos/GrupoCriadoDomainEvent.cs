namespace FormaOs.Modulo.VideoTV.Domain.Grupos;
public sealed class GrupoCriadoDomainEvent(string nome) : DomainEvent
{
    public string Nome { get; init; } = nome;
}

