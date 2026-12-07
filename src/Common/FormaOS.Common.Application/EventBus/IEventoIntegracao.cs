namespace FormaOS.Common.Application.EventBus;
public interface IEventoIntegracao
{
    Guid Id { get; }
    DateTime ProcessadoUtc { get; }
}
