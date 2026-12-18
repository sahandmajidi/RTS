using Entities.Common.Users;

namespace Services.Common.Users;

public class GetUser(IDb db) : IGetUser
{
    public User Respond(int userId)
    {
        return db.Query<User>().First(i => i.Id == userId);
    }
}