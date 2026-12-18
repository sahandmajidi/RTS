using Entities.Common;
using Entities.Common.Authorization;

namespace Services.Common.Authorization;

public sealed class PermissionService(IDb db) : IPermissionService
{
    public IReadOnlySet<string> GetPermissionKeys(Actor? actor, string applicationKey)
    {
        if (actor is null || !actor.IsAuthenticated || string.IsNullOrWhiteSpace(applicationKey))
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var assignedRoleIds = db.Query<UserRole>()
            .Where(item => item.UserId == actor.UserId)
            .Select(item => item.RoleId)
            .ToList();

        var eligibleRoles = db.Query<Role>()
            .Where(item => item.ApplicationKey == applicationKey &&
                          item.Enabled &&
                          (item.LegacyUserType == null || item.LegacyUserType == (int)actor.UserType))
            .ToList();

        var roleIds = eligibleRoles
            .Where(item => item.LegacyUserType == (int)actor.UserType || assignedRoleIds.Contains(item.Id))
            .Select(item => item.Id)
            .Distinct()
            .ToList();

        if (roleIds.Count == 0)
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        return db.Query<RolePermission>()
            .Where(item => roleIds.Contains(item.RoleId))
            .Join(db.Query<Permission>(),
                rolePermission => rolePermission.PermissionId,
                permission => permission.Id,
                (_, permission) => permission)
            .Where(permission => permission.ApplicationKey == applicationKey && permission.Enabled)
            .Select(permission => permission.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public bool HasPermission(Actor? actor, string applicationKey, string permissionKey)
    {
        return GetPermissionKeys(actor, applicationKey).Contains(permissionKey);
    }
}
