using Entities.Common;

namespace Entities.Common.Authorization;

public class MenuItemPermission : IEntity
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public int PermissionId { get; set; }
}
