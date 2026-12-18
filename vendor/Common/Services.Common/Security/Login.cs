using Entities.Common;
using Entities.Common.Security;
using Entities.Common.Users;

namespace Services.Common.Security;

public class Login(
    IDb db,
    IActorService actorService,
    ILogoutUser logoutUser,
    ITimeService timeService,
    IAuditService auditService)
    : ILogin
{
    private const int MaxFailedAttempts = 5;
    private const int LockoutMinutes = 15;
    private static readonly string DummyPasswordHash = HashPassword.Hash("dummy", "not-a-real-password");

    public Actor Respond(string username, string password, string ipAddress, string userAgent)
    {
        var user = db.Set<User>().SingleOrDefault(i => i.Username == username);

        var isLockedOut = IsAccountLocked(username, ipAddress);
        if (isLockedOut)
        {
            _ = HashPassword.Verify(username, password, DummyPasswordHash);
            RecordAttempt(username, ipAddress, userAgent, false, "Account locked");
            auditService.Log(AuditEventType.AccountLocked, username, $"IP: {ipAddress}");
            throw new LoginFailedException();
        }

        if (user == null)
        {
            _ = HashPassword.Verify(username, password, DummyPasswordHash);
            RecordAttempt(username, ipAddress, userAgent, false, "User not found");
            auditService.Log(AuditEventType.LoginFailed, username, $"IP: {ipAddress} - User not found");
            throw new LoginFailedException();
        }

        if (!user.Enabled)
        {
            _ = HashPassword.Verify(username, password, DummyPasswordHash);
            RecordAttempt(username, ipAddress, userAgent, false, "Account disabled");
            auditService.Log(AuditEventType.LoginFailed, username, $"IP: {ipAddress} - Account disabled");
            throw new LoginFailedException();
        }

        if (!HashPassword.Verify(username, password, user.Password))
        {
            RecordAttempt(username, ipAddress, userAgent, false, "Wrong password");
            auditService.Log(AuditEventType.LoginFailed, username, $"IP: {ipAddress} - Wrong password");
            throw new LoginFailedException();
        }

        RecordAttempt(username, ipAddress, userAgent, true, null);
        ClearFailedAttempts(username, ipAddress);
        auditService.Log(AuditEventType.LoginSuccess, username, $"IP: {ipAddress}");

        logoutUser.Respond(user.Username);

        var actor = new Actor
        {
            IsAuthenticated = true,
            UserId = user.Id,
            FullName = user.FullName,
            UserType = user.UserType
        };

        actorService.SetActor(actor);

        return actor;
    }

    private bool IsAccountLocked(string username, string ipAddress)
    {
        var cutoff = timeService.Now.AddMinutes(-LockoutMinutes);
        var recentFailures = db.Query<LoginAttempt>()
            .Count(a => a.Username == username
                        && a.IpAddress == ipAddress
                        && !a.IsSuccessful
                        && a.AttemptTime > cutoff);

        return recentFailures >= MaxFailedAttempts;
    }

    private void ClearFailedAttempts(string username, string ipAddress)
    {
        var cutoff = timeService.Now.AddMinutes(-LockoutMinutes);
        var oldAttempts = db.Set<LoginAttempt>()
            .Where(a => a.Username == username && a.IpAddress == ipAddress && a.AttemptTime > cutoff)
            .ToList();

        db.Set<LoginAttempt>().RemoveRange(oldAttempts);
        db.Save();
    }

    private void RecordAttempt(string username, string ipAddress, string userAgent, bool isSuccess, string? reason)
    {
        var attempt = new LoginAttempt
        {
            Username = username,
            IpAddress = ipAddress,
            UserAgent = userAgent ?? string.Empty,
            IsSuccessful = isSuccess,
            AttemptTime = timeService.Now,
            FailureReason = reason
        };

        db.Set<LoginAttempt>().Add(attempt);
        db.Save();
    }
}

public sealed class LoginFailedException : Exception
{
    public LoginFailedException() : base("نام کاربری یا رمز عبور اشتباه است.")
    {
    }
}
