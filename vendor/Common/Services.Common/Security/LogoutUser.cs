using Entities.Common;
using Entities.Common.Security;

namespace Services.Common.Security;

public class LogoutUser(IDb db, ITimeService timeService, IAuditService auditService) : ILogoutUser
{
    public void Respond(string username)
    {
        var sessions = db.Set<AppSession>().Where(s => s.Username == username).ToList();

        foreach (var item in sessions)
        {
            item.LastAccess = timeService.Now;
            item.Authenticated = false;
        }

        db.Save();
        auditService.Log(AuditEventType.Logout, username);
    }
}