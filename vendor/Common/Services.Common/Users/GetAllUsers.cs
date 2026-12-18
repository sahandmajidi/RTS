using Entities.Common.Users;

namespace Services.Common.Users;

public class GetAllUsers(IDb db) : IGetAllUsers
{
    public List<User> Respond()
    {
        return db.Query<User>().ToList();
    }
}