namespace FormaOS.Common.Application.EventBus;
public interface IEventoIntegracaoHandler<in TIntegrationEvent> : IEventoIntegracaoHandler
    where TIntegrationEvent : IEventoIntegracao
{
    Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

}
public interface IEventoIntegracaoHandler
{
    Task Handle(IEventoIntegracao integrationEvent, CancellationToken cancellationToken = default);
}

