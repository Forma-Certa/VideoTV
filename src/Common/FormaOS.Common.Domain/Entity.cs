
namespace FormaOS.Common.Domain;
public abstract class Entity
{
    private readonly List<IDomainEvent> _eventos = [];
    protected Entity() { }
    public IReadOnlyCollection<IDomainEvent> Eventos => _eventos.ToList();
    public void LimparEventos() => _eventos.Clear();
    protected void Disparar(IDomainEvent evento) => _eventos.Add(evento);
}
