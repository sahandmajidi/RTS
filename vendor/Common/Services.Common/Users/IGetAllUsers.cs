using Entities.Common.Users;

namespace Services.Common.Users;

public interface IGetAllUsers
{
    List<User> Respond();
}