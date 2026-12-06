using Entities.Common.Security;
using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Common;
using Services.Common.Security;
using Web.Common.Sessions;

namespace RTS.Pages;

public class LogoutModel(ICookieService cookieService, IActorService actorService, IDb db, IAuditService auditService) : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Index");

    public IActionResult OnPost()
    {
        var actor = actorService.GetActor();
        var username = actor is null
            ? null
            : db.Query<User>().Where(user => user.Id == actor.UserId).Select(user => user.Username).SingleOrDefault();
        cookieService.Remove();
        if (!string.IsNullOrWhiteSpace(username))
            auditService.Log(AuditEventType.Logout, username);
        return RedirectToPage("/Index");
    }
}
