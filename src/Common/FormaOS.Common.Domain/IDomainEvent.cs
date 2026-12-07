using MediatR;

namespace FormaOS.Common.Domain;
public interface IDomainEvent : INotification
{
    Guid Id { get; }
    DateTime ProcessadoUtc { get; }
}
