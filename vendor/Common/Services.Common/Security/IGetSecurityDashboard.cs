using Entities.Common.Security;

namespace Services.Common.Security;

public interface IGetSecurityDashboard
{
    SecurityDashboardData Respond();
}

public class SecurityDashboardData
{
    public List<ActiveSession> ActiveSessions { get; set; } = [];
    public List<RecentLoginAttempt> RecentFailedLogins { get; set; } = [];
    public List<AuditLogEntry> RecentAuditLogs { get; set; } = [];
    public int TotalFailedAttempts24H { get; set; }
    public int TotalActiveSessions { get; set; }
}

public class ActiveSession
{
    public string Username { get; set; } = null!;
    public string IpAddress { get; set; } = null!;
    public string UserAgent { get; set; } = null!;
    public DateTime Started { get; set; }
    public DateTime LastAccess { get; set; }
}

public class RecentLoginAttempt
{
    public string Username { get; set; } = null!;
    public string IpAddress { get; set; } = null!;
    public DateTime AttemptTime { get; set; }
    public string? FailureReason { get; set; }
}

public class AuditLogEntry
{
    public string? Username { get; set; }
    public string IpAddress { get; set; } = null!;
    public AuditEventType EventType { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }
}
