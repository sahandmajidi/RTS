namespace Entities.Common.Security;

public class AuditLog : IEntity
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string IpAddress { get; set; } = null!;
    public string UserAgent { get; set; } = null!;
    public AuditEventType EventType { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }
}

public enum AuditEventType
{
    LoginSuccess = 1,
    LoginFailed = 2,
    Logout = 3,
    SessionHijackDetected = 4,
    AccountLocked = 5,
    PasswordChanged = 6,
    UserCreated = 7,
    UserDeleted = 8,
    RolePermissionsChanged = 9
}
