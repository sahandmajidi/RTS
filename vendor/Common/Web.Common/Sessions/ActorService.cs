using System.Text.Json;
using System.Security.Cryptography;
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
    private static readonly object ActorCacheKey = new();
    private HttpContext HttpContext => httpContextAccessor.HttpContext!;

    public void SetActor(Actor actor)
    {
        // Always rotate the identifier after authentication to prevent session fixation.
        var sessionId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        cookieService.Append(sessionId);

        var actorData = JsonSerializer.Serialize(actor);
        var now = timeService.Now;

        var username = db.Query<User>().GetById(actor.UserId, i => i.Username);

        var appSession = new AppSession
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

        db.Save();
        HttpContext.Items[ActorCacheKey] = actor;
    }

    public Actor? GetActor()
    {
        if (HttpContext.Items.TryGetValue(ActorCacheKey, out var cachedActor))
            return cachedActor as Actor;

        var actor = GetActorFromSession();
        HttpContext.Items[ActorCacheKey] = actor;
        return actor;
    }

    private Actor? GetActorFromSession()
    {
        var sessionId = cookieService.Get();

        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        var appSession = db.Set<AppSession>().SingleOrDefault(s => s.Key == sessionId);

        if (appSession == null)
            return null;

        if (appSession.LastAccess.AddHours(2) < timeService.Now)
        {
            appSession.Authenticated = false;
            db.Save();
            cookieService.Remove();
            return null;
        }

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

        var actor = JsonSerializer.Deserialize<Actor>(appSession.ExtraInfo);
        var user = actor is null ? null : db.Set<User>().SingleOrDefault(u => u.Id == actor.UserId);
        if (actor is null || user is null || !user.Enabled || user.UserType != actor.UserType)
        {
            appSession.Authenticated = false;
            db.Save();
            cookieService.Remove();
            return null;
        }

        appSession.LastAccess = timeService.Now;
        db.Save();

        return actor;
    }

    public bool IsAuthenticated => GetActor()?.IsAuthenticated ?? false;
    public int UserId => GetActor()?.UserId ?? 0;
    public UserType UserType => GetActor()?.UserType ?? UserType.Unknown;
}
