using Entities.Common.Authorization;
using Entities.Common.Security;
using Services.Common.Security;

namespace Services.Common.Authorization;

public sealed class SetRolePermissions(IDb db, IAuditService auditService) : ISetRolePermissions
{
    public void Respond(ISetRolePermissions.Request request)
    {
        var role = db.Query<Role>().SingleOrDefault(item =>
            item.Id == request.RoleId && item.ApplicationKey == request.ApplicationKey && item.Enabled);

        if (role is null)
            throw new InvalidOperationException("نقش انتخاب‌شده معتبر نیست.");

        var requestedPermissionIds = request.PermissionIds.Distinct().ToHashSet();
        var enabledPermissions = db.Query<Permission>()
            .Where(item => item.ApplicationKey == request.ApplicationKey && item.Enabled)
            .ToList();
        var enabledPermissionIds = enabledPermissions.Select(item => item.Id).ToHashSet();

        if (requestedPermissionIds.Any(id => !enabledPermissionIds.Contains(id)))
            throw new InvalidOperationException("یک یا چند مجوز انتخاب‌شده معتبر یا فعال نیستند.");

        if (role.Key.Equals("sys-admin", StringComparison.OrdinalIgnoreCase))
        {
            var roleManagementPermission = enabledPermissions.FirstOrDefault(item =>
                item.Key.Equals("rts.roles.manage", StringComparison.OrdinalIgnoreCase));
            if (roleManagementPermission is not null)
                requestedPermissionIds.Add(roleManagementPermission.Id);
        }

        var existingAssignments = db.Set<RolePermission>()
            .Where(item => item.RoleId == role.Id)
            .ToList();
        var existingPermissionIds = existingAssignments.Select(item => item.PermissionId).ToHashSet();
        var addedPermissionIds = requestedPermissionIds.Except(existingPermissionIds).ToList();
        var removedPermissionIds = existingPermissionIds.Except(requestedPermissionIds).ToList();

        if (addedPermissionIds.Count == 0 && removedPermissionIds.Count == 0)
            return;

        db.Set<RolePermission>().RemoveRange(existingAssignments
            .Where(item => removedPermissionIds.Contains(item.PermissionId)));

        foreach (var permissionId in addedPermissionIds)
        {
            db.Set<RolePermission>().Add(new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permissionId
            });
        }

        db.Save();
        var changedKeys = enabledPermissions
            .Where(item => addedPermissionIds.Contains(item.Id) || removedPermissionIds.Contains(item.Id))
            .Select(item => item.Key)
            .OrderBy(item => item, StringComparer.OrdinalIgnoreCase);
        auditService.Log(
            AuditEventType.RolePermissionsChanged,
            request.PerformedBy,
            $"Application: {request.ApplicationKey}; Role: {role.Key}; Changed permissions: {string.Join(", ", changedKeys)}");
    }
}
