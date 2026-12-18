using Entities.Common;

namespace Entities.Common.Authorization;

public class RolePermission : IEntity
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
