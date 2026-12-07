namespace FormaOS.Common.Application.Shared.Clock;
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
