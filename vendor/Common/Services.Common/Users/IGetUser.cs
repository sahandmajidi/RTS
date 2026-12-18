using Entities.Common.Users;

namespace Services.Common.Users;

public interface IGetUser
{
    User Respond(int userId);
}