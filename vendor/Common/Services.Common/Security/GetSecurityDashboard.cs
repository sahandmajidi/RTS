using Entities.Common;
using Entities.Common.Security;

namespace Services.Common.Security;

public class GetSecurityDashboard(IDb db, ITimeService timeService) : IGetSecurityDashboard
{
    public SecurityDashboardData Respond()
    {
        var now = timeService.Now;
        var last24H = now.AddHours(-24);

        var activeSessions = db.Set<AppSession>()
            .Where(s => s.Authenticated && s.LastAccess.AddHours(2) > now)
            .OrderByDescending(s => s.LastAccess)
            .Select(s => new ActiveSession
            {
                Username = s.Username,
                IpAddress = s.Host,
                UserAgent = s.Agent,
                Started = s.Started,
                LastAccess = s.LastAccess
            })
            .ToList();

        var recentFailedLogins = db.Query<LoginAttempt>()
            .Where(a => !a.IsSuccessful && a.AttemptTime > last24H)
            .OrderByDescending(a => a.AttemptTime)
            .Take(50)
            .Select(a => new RecentLoginAttempt
            {
                Username = a.Username,
                IpAddress = a.IpAddress,
                AttemptTime = a.AttemptTime,
                FailureReason = a.FailureReason
            })
            .ToList();

        var recentAuditLogs = db.Query<AuditLog>()
            .Where(a => a.Timestamp > last24H)
            .OrderByDescending(a => a.Timestamp)
            .Take(100)
            .Select(a => new AuditLogEntry
            {
                Username = a.Username,
                IpAddress = a.IpAddress,
                EventType = a.EventType,
                Timestamp = a.Timestamp,
                Details = a.Details
            })
            .ToList();

        var totalFailed = db.Query<LoginAttempt>()
            .Count(a => !a.IsSuccessful && a.AttemptTime > last24H);

        return new SecurityDashboardData
        {
            ActiveSessions = activeSessions,
            RecentFailedLogins = recentFailedLogins,
            RecentAuditLogs = recentAuditLogs,
            TotalFailedAttempts24H = totalFailed,
            TotalActiveSessions = activeSessions.Count
        };
    }
}
