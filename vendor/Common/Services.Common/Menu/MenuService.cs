using Entities.Common;
using Entities.Common.Authorization;
using Services.Common.Authorization;

namespace Services.Common.Menu;

public sealed class MenuService(IDb db, IPermissionService permissionService) : IMenuService
{
    public IReadOnlyList<MenuItemViewModel> GetMenu(string applicationKey, string area, Actor? actor = null)
    {
        var items = db.Query<MenuItem>()
            .Where(item => item.ApplicationKey == applicationKey &&
                          item.Area == area &&
                          item.Enabled)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();

        if (items.Count == 0)
            return [];

        var itemIds = items.Select(item => item.Id).ToList();
        var links = db.Query<MenuItemPermission>()
            .Where(item => itemIds.Contains(item.MenuItemId))
            .ToList();

        var permissionIds = links.Select(item => item.PermissionId).Distinct().ToList();
        var permissionKeys = permissionService.GetPermissionKeys(actor, applicationKey);
        var permissions = db.Query<Permission>()
            .Where(item => permissionIds.Contains(item.Id))
            .ToDictionary(item => item.Id, item => item.Key);

        var visibleItems = items
            .Where(item =>
            {
                var required = links.Where(link => link.MenuItemId == item.Id).ToList();
                return required.Count == 0 || required.Any(link =>
                    permissions.TryGetValue(link.PermissionId, out var key) && permissionKeys.Contains(key));
            })
            .Select(item => new MenuItemViewModel
            {
                Id = item.Id,
                Key = item.Key,
                Title = item.Title,
                Url = item.Url,
                Icon = item.Icon,
                ParentId = item.ParentId,
                SortOrder = item.SortOrder
            })
            .ToDictionary(item => item.Id);

        var roots = new List<MenuItemViewModel>();
        foreach (var item in visibleItems.Values.OrderBy(item => item.SortOrder).ThenBy(item => item.Id))
        {
            if (item.ParentId is int parentId && visibleItems.TryGetValue(parentId, out var parent))
                parent.Children.Add(item);
            else
                roots.Add(item);
        }

        return roots;
    }
}
