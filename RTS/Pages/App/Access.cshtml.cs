using Entities.Common.Authorization;
using Entities.Common.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Common;
using Services.Common.Authorization;
using Web.Common.Extensions;

namespace RTS.Pages.App;

public class AccessModel(IDb db, ISetRolePermissions setRolePermissions) : RtsPermissionPageModel
{
    private const string ApplicationKey = "rts";

    protected override string RequiredPermission => "rts.roles.manage";

    [BindProperty(SupportsGet = true)]
    public int RoleId { get; set; }

    [BindProperty]
    public List<int> SelectedPermissionIds { get; set; } = [];

    public List<SelectListItem> RoleOptions { get; private set; } = [];
    public List<PermissionOption> MenuPermissions { get; private set; } = [];
    public List<PermissionOption> OtherPermissions { get; private set; } = [];
    public string SelectedRoleTitle { get; private set; } = string.Empty;
    public bool IsSystemAdministratorRole { get; private set; }

    public void OnGet() => LoadAccessData();

    public IActionResult OnPostSave()
    {
        var actor = HttpContext.GetActor();

        try
        {
            setRolePermissions.Respond(new ISetRolePermissions.Request
            {
                ApplicationKey = ApplicationKey,
                RoleId = RoleId,
                PermissionIds = SelectedPermissionIds,
                PerformedBy = actor is null
                    ? null
                    : db.Query<User>()
                        .Where(item => item.Id == actor.UserId)
                        .Select(item => item.Username)
                        .FirstOrDefault()
            });

            TempData["SuccessMessage"] = "دسترسی‌های نقش ذخیره شد.";
            return RedirectToPage(new { roleId = RoleId });
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadAccessData();
            return Page();
        }
    }

    private void LoadAccessData()
    {
        var roles = db.Query<Role>()
            .Where(item => item.ApplicationKey == ApplicationKey && item.Enabled)
            .OrderBy(item => item.Title)
            .ToList();

        if (roles.Count == 0)
            return;

        if (roles.All(item => item.Id != RoleId))
            RoleId = roles[0].Id;

        var selectedRole = roles.Single(item => item.Id == RoleId);
        SelectedRoleTitle = selectedRole.Title;
        IsSystemAdministratorRole = selectedRole.Key.Equals("sys-admin", StringComparison.OrdinalIgnoreCase);
        RoleOptions = roles.Select(role => new SelectListItem
        {
            Text = role.LegacyUserType is null ? $"{role.Title} (نقش مستقل)" : role.Title,
            Value = role.Id.ToString(),
            Selected = role.Id == RoleId
        }).ToList();

        var permissions = db.Query<Permission>()
            .Where(item => item.ApplicationKey == ApplicationKey && item.Enabled)
            .OrderBy(item => item.Title)
            .ToList();
        var menuItems = db.Query<MenuItem>()
            .Where(item => item.ApplicationKey == ApplicationKey && item.Area == "admin" && item.Enabled)
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .ToList();
        var menuItemIds = menuItems.Select(item => item.Id).ToList();
        var menuLinks = db.Query<MenuItemPermission>()
            .Where(item => menuItemIds.Contains(item.MenuItemId))
            .ToList();
        var menuById = menuItems.ToDictionary(item => item.Id);
        var permissionIdsUsedByMenus = menuLinks.Select(item => item.PermissionId).ToHashSet();
        var selectedPermissionIds = db.Query<RolePermission>()
            .Where(item => item.RoleId == RoleId)
            .Select(item => item.PermissionId)
            .ToHashSet();

        PermissionOption ToOption(Permission permission)
        {
            var linkedMenuTitles = menuLinks
                .Where(link => link.PermissionId == permission.Id && menuById.ContainsKey(link.MenuItemId))
                .Select(link => menuById[link.MenuItemId].Title)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new PermissionOption
            {
                Id = permission.Id,
                Key = permission.Key,
                Title = permission.Title,
                MenuTitles = linkedMenuTitles,
                IsSelected = selectedPermissionIds.Contains(permission.Id) ||
                    (IsSystemAdministratorRole && permission.Key.Equals("rts.roles.manage", StringComparison.OrdinalIgnoreCase))
            };
        }

        MenuPermissions = permissions
            .Where(item => permissionIdsUsedByMenus.Contains(item.Id))
            .Select(ToOption)
            .ToList();
        OtherPermissions = permissions
            .Where(item => !permissionIdsUsedByMenus.Contains(item.Id))
            .Select(ToOption)
            .ToList();
    }

    public sealed class PermissionOption
    {
        public int Id { get; init; }
        public string Key { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public List<string> MenuTitles { get; init; } = [];
        public bool IsSelected { get; init; }
    }
}
