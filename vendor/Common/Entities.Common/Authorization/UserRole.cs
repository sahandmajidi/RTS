using Entities.Common;

namespace Entities.Common.Authorization;

public class UserRole : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
}
