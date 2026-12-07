namespace FormaOS.Common.Application.EventBus;
public abstract class EventoIntegracao : IEventoIntegracao
{
    protected EventoIntegracao(Guid id, DateTime processadoUtc)
    {
        Id = id;
        ProcessadoUtc = processadoUtc;
    }

    public Guid Id { get; init; }

    public DateTime ProcessadoUtc { get; init; }

}
