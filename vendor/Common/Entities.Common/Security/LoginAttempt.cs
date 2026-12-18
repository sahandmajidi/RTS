namespace Entities.Common.Security;

public class LoginAttempt : IEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string IpAddress { get; set; } = null!;
    public string UserAgent { get; set; } = null!;
    public bool IsSuccessful { get; set; }
    public DateTime AttemptTime { get; set; }
    public string? FailureReason { get; set; }
}
