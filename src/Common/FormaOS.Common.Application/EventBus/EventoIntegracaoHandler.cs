namespace FormaOS.Common.Application.EventBus;
public abstract class EventoIntegracaoHandler<TIntegrationEvent> : IEventoIntegracaoHandler<TIntegrationEvent>
    where TIntegrationEvent : IEventoIntegracao
{
    public abstract Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
    public Task Handle(IEventoIntegracao integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((TIntegrationEvent)integrationEvent, cancellationToken);
}
