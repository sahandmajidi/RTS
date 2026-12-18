using Entities.Common;

namespace Services.Common.Authorization;

public interface IPermissionService
{
    IReadOnlySet<string> GetPermissionKeys(Actor? actor, string applicationKey);
    bool HasPermission(Actor? actor, string applicationKey, string permissionKey);
}
