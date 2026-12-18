using Entities.Common;
using Entities.Common.Users;

namespace Services.Common.Security;

public interface IActorService
{
    void SetActor(Actor actor);
    Actor? GetActor();

    UserType UserType { get; }
    int UserId { get; }
}