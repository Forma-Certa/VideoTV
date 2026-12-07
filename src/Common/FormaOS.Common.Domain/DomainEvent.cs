namespace FormaOS.Common.Domain;
public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        ProcessadoUtc = DateTime.UtcNow;
    }
    protected DomainEvent(Guid id, DateTime occurredOnUtc)
    {
        Id = id;
        ProcessadoUtc = occurredOnUtc;
    }
    public Guid Id { get; init; }
    public DateTime ProcessadoUtc { get; init; }
}
