using Entities.Common;
using Entities.Common.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Services.Common.Security;
using Services.Common.Users;

namespace Web.Common.Extensions;

public static class AuthHttpContextExtensions
{
    public static Actor? GetActor(this HttpContext context)
    {
        var actorService = context.RequestServices.GetService<IActorService>();
        return actorService?.GetActor();
    }

    public static List<User>? GetAllUsers(this HttpContext context)
    {
        var getAllUsers = context.RequestServices.GetService<IGetAllUsers>();
        return getAllUsers?.Respond();
    }
}
