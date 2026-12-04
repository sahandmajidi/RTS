using Services.Common;

namespace Services;

/// <summary>
/// PostgreSQL uses timestamptz for the shared DateTime columns, so RTS keeps its
/// persistence timestamps in UTC without changing the shared Common behavior.
/// </summary>
public sealed class RtsTimeService : ITimeService
{
    public DateTime Now => DateTime.UtcNow;
}
