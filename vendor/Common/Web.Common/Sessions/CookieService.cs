using Entities.Common;
using Microsoft.AspNetCore.Http;
using Services.Common;

namespace Web.Common.Sessions;

public class CookieService(IDb db, IHttpContextAccessor httpContextAccessor, ITimeService timeService) : ICookieService
{
    private const string CookieName = "TrussSessionId";

    private HttpContext HttpContext => httpContextAccessor.HttpContext!;

    public void Append(string sessionId)
    {
        var isHttps = HttpContext.Request.IsHttps ||
                      string.Equals(HttpContext.Request.Headers["X-Forwarded-Proto"], "https",
                          StringComparison.OrdinalIgnoreCase);

        var cookieOptions = new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddHours(2),
            HttpOnly = true,
            Secure = isHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };

        HttpContext.Response.Cookies.Delete(CookieName);
        HttpContext.Response.Cookies.Append(CookieName, sessionId, cookieOptions);
    }

    public string? Get()
    {
        return TryGetSessionId(out var sessionId) ? sessionId : null;
    }

    private bool TryGetSessionId(out string? sessionId)
    {
        sessionId = null;
        return HttpContext?.Request?.Cookies.TryGetValue(CookieName, out sessionId) ?? false;
    }

    public void RemoveAllSessionsForUser(string username)
    {
        if (TryGetSessionId(out _))
        {
            var sessions = db.Set<AppSession>().Where(s => s.Username == username).ToList();

            foreach (var session in sessions)
                UpdateSessionAsInvalid(session);

            db.Save();
            DeleteCookie();
        }
    }

    public void Remove()
    {
        if (TryGetSessionId(out var sessionId))
        {
            var sessions = db.Set<AppSession>().Where(s => s.Key == sessionId).ToList();

            foreach (var session in sessions)
            {
                UpdateSessionAsInvalid(session);
            }

            db.Save();
            DeleteCookie();
        }
    }

    private void DeleteCookie()
    {
        HttpContext?.Response?.Cookies.Delete(CookieName);
    }

    private void UpdateSessionAsInvalid(AppSession session)
    {
        session.LastAccess = timeService.Now;
        session.Authenticated = false;
    }
}
