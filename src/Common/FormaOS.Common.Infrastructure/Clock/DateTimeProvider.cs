

using FormaOS.Common.Application.Shared.Clock;

namespace FormaOS.Common.Infrastructure.Clock;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
