using System.Text.Json;
using Entities.Common;
using Entities.Common.Security;
using Entities.Common.Users;
using Microsoft.AspNetCore.Http;
using Services.Common;
using Services.Common.Security;

namespace Web.Common.Sessions;

public class ActorService(
    IDb db,
    IHttpContextAccessor httpContextAccessor,
    ITimeService timeService,
    ICookieService cookieService,
    IAuditService auditService)
    : IActorService
{
    private HttpContext HttpContext => httpContextAccessor.HttpContext!;

    public void SetActor(Actor actor)
    {
        var sessionId = cookieService.Get();

        if (string.IsNullOrWhiteSpace(sessionId))
        {
            sessionId = Guid.NewGuid().ToString();
            cookieService.Append(sessionId);
        }

        var actorData = JsonSerializer.Serialize(actor);
        var now = timeService.Now;

        var appSession = db.Set<AppSession>().SingleOrDefault(s => s.Key == sessionId);
        var username = db.Query<User>().GetById(actor.UserId, i => i.Username);

        if (appSession == null)
        {
            appSession = new AppSession
            {
                Key = sessionId,
                Authenticated = actor.IsAuthenticated,
                Agent = HttpContext.Request.Headers["User-Agent"].ToString(),
                Host = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                Username = username ?? string.Empty,
                Started = now,
                LastAccess = now,
                ExtraInfo = actorData
            };

            db.Set<AppSession>().Add(appSession);
        }
        else
        {
            appSession.Authenticated = actor.IsAuthenticated;
            appSession.LastAccess = now;
            appSession.ExtraInfo = actorData;
            db.Set<AppSession>().Update(appSession);
        }

        db.Save();
    }

    public Actor? GetActor()
    {
        var sessionId = cookieService.Get();

        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        var appSession = db.Set<AppSession>().SingleOrDefault(s => s.Key == sessionId);

        if (appSession == null || appSession.LastAccess.AddHours(2) < timeService.Now)
            return null;

        if (!appSession.Authenticated)
            return null;

        var currentIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        var currentAgent = HttpContext.Request.Headers["User-Agent"].ToString();

        if (!string.Equals(appSession.Host, currentIp, StringComparison.Ordinal) ||
            !string.Equals(appSession.Agent, currentAgent, StringComparison.Ordinal))
        {
            auditService.Log(AuditEventType.SessionHijackDetected, appSession.Username,
                $"Session IP/UA mismatch. Session IP: {appSession.Host}, Current IP: {currentIp}");

            appSession.Authenticated = false;
            db.Save();

            cookieService.Remove();
            return null;
        }

        appSession.LastAccess = timeService.Now;
        db.Save();

        return JsonSerializer.Deserialize<Actor>(appSession.ExtraInfo);
    }

    public bool IsAuthenticated => GetActor()?.IsAuthenticated ?? false;
    public int UserId => GetActor()?.UserId ?? 0;
    public UserType UserType => GetActor()?.UserType ?? UserType.Unknown;
}
