using Entities.Common.Security;

namespace Services.Common.Security;

public interface IAuditService
{
    void Log(AuditEventType eventType, string? username, string? details = null);
}
