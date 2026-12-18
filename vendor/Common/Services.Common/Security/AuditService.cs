using Entities.Common.Security;
using Microsoft.AspNetCore.Http;

namespace Services.Common.Security;

public class AuditService(IDb db, IHttpContextAccessor httpContextAccessor, ITimeService timeService) : IAuditService
{
    public void Log(AuditEventType eventType, string? username, string? details = null)
    {
        var context = httpContextAccessor.HttpContext;
        var ipAddress = context?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = context?.Request?.Headers["User-Agent"].ToString() ?? "unknown";

        var log = new AuditLog
        {
            EventType = eventType,
            Username = username,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Timestamp = timeService.Now,
            Details = details
        };

        db.Set<AuditLog>().Add(log);
        db.Save();
    }
}
