using Entities.Common.Authorization;
using Entities.Common.Users;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsMenuSeeder
{
    private const string ApplicationKey = "rts";

    public static void Seed(IDb db)
    {
        var permissionDefinitions = new[]
        {
            new PermissionDefinition("rts.dashboard.view", "مشاهده داشبورد"),
            new PermissionDefinition("rts.content.manage", "مدیریت محتوای سایت"),
            new PermissionDefinition("rts.users.manage", "مدیریت کاربران"),
            new PermissionDefinition("rts.security.view", "مشاهده امنیت و لاگ‌ها"),
            new PermissionDefinition("rts.about.view", "مشاهده درباره من"),
            new PermissionDefinition("rts.services.view", "مشاهده خدمات"),
            new PermissionDefinition("rts.calculator.view", "مشاهده محاسبه‌گر قیمت"),
            new PermissionDefinition("rts.assessment.view", "مشاهده ارزیابی کارخانه"),
            new PermissionDefinition("rts.gallery.view", "مشاهده گالری"),
            new PermissionDefinition("rts.articles.view", "مشاهده مقالات"),
            new PermissionDefinition("rts.seminars.view", "مشاهده سمینارها"),
            new PermissionDefinition("rts.seminars.manage", "مدیریت سمینارها"),
            new PermissionDefinition("rts.pricing.manage", "مدیریت نرخ‌های محاسبه‌گر"),
            new PermissionDefinition("rts.assessments.manage", "مدیریت ارزیابی‌ها"),
            new PermissionDefinition("rts.leads.manage", "مدیریت سرنخ‌ها"),
            new PermissionDefinition("rts.media.manage", "مدیریت رسانه"),
            new PermissionDefinition("rts.roles.manage", "مدیریت نقش‌ها و مجوزها")
        };

        foreach (var definition in permissionDefinitions)
        {
            var permission = db.Set<Permission>().SingleOrDefault(item =>
                item.ApplicationKey == ApplicationKey && item.Key == definition.Key);

            if (permission is null)
            {
                db.Set<Permission>().Add(new Permission
                {
                    ApplicationKey = ApplicationKey,
                    Key = definition.Key,
                    Title = definition.Title,
                    Enabled = true
                });
            }
            else if (!permission.Enabled || permission.Title != definition.Title)
            {
                permission.Enabled = true;
                permission.Title = definition.Title;
            }
        }

        var roleDefinitions = new[]
        {
            new RoleDefinition("sys-admin", "مدیر کل", (int)UserType.SysAdmin),
            new RoleDefinition("admin", "مدیر عملیاتی", (int)UserType.Admin),
            new RoleDefinition("content-manager", "مدیر محتوا", (int)UserType.ContentManager),
            new RoleDefinition("pricing-manager", "مدیر قیمت‌گذاری", null),
            new RoleDefinition("event-manager", "مدیر رویدادها", null),
            new RoleDefinition("sales-manager", "مدیر سرنخ‌ها", null)
        };

        foreach (var definition in roleDefinitions)
        {
            var role = db.Set<Role>().SingleOrDefault(item =>
                item.ApplicationKey == ApplicationKey && item.Key == definition.Key);

            if (role is null)
            {
                db.Set<Role>().Add(new Role
                {
                    ApplicationKey = ApplicationKey,
                    Key = definition.Key,
                    Title = definition.Title,
                    LegacyUserType = definition.LegacyUserType,
                    Enabled = true
                });
            }
            else
            {
                role.Title = definition.Title;
                role.LegacyUserType = definition.LegacyUserType;
                role.Enabled = true;
            }
        }

        db.Save();

        var permissions = db.Query<Permission>()
            .Where(item => item.ApplicationKey == ApplicationKey)
            .ToDictionary(item => item.Key, StringComparer.OrdinalIgnoreCase);
        var roles = db.Query<Role>()
            .Where(item => item.ApplicationKey == ApplicationKey)
            .ToDictionary(item => item.Key, StringComparer.OrdinalIgnoreCase);

        var rolePermissions = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["sys-admin"] = permissions.Keys.ToArray(),
            ["admin"] = ["rts.dashboard.view", "rts.seminars.view", "rts.leads.manage", "rts.assessments.manage"],
            ["content-manager"] = ["rts.dashboard.view", "rts.content.manage", "rts.about.view", "rts.services.view", "rts.gallery.view", "rts.articles.view"],
            ["pricing-manager"] = ["rts.dashboard.view", "rts.calculator.view", "rts.pricing.manage"],
            ["event-manager"] = ["rts.dashboard.view", "rts.seminars.view", "rts.seminars.manage"],
            ["sales-manager"] = ["rts.dashboard.view", "rts.assessment.view", "rts.assessments.manage", "rts.leads.manage"]
        };

        foreach (var (roleKey, permissionKeys) in rolePermissions)
        {
            if (!roles.TryGetValue(roleKey, out var role))
                continue;

            foreach (var permissionKey in permissionKeys.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!permissions.TryGetValue(permissionKey, out var permission))
                    continue;

                var exists = db.Set<RolePermission>().Any(item =>
                    item.RoleId == role.Id && item.PermissionId == permission.Id);

                if (!exists)
                    db.Set<RolePermission>().Add(new RolePermission { RoleId = role.Id, PermissionId = permission.Id });
            }
        }

        SeedMenu(db, permissions);
        db.Save();

        foreach (var user in db.Set<User>().Where(item => item.UserType != UserType.Unknown).ToList())
        {
            var roleKey = user.UserType switch
            {
                UserType.SysAdmin => "sys-admin",
                UserType.Admin => "admin",
                UserType.ContentManager => "content-manager",
                _ => null
            };

            if (roleKey is null || !roles.TryGetValue(roleKey, out var role))
                continue;

            var exists = db.Set<UserRole>().Any(item => item.UserId == user.Id && item.RoleId == role.Id);
            if (!exists)
                db.Set<UserRole>().Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        }

        db.Save();
    }

    private static void SeedMenu(IDb db, IReadOnlyDictionary<string, Permission> permissions)
    {
        var definitions = new[]
        {
            new MenuDefinition("public", "home", "خانه", "/", "⌂", 10),
            new MenuDefinition("public", "about", "درباره من", "/about", "◌", 20),
            new MenuDefinition("public", "services", "خدمات منتوری", "/services", "◈", 30),
            new MenuDefinition("public", "price", "محاسبه قیمت تیرچه", "/price", "▤", 40),
            new MenuDefinition("public", "assessment", "ارزیابی کارخانه", "/assessment", "◎", 50),
            new MenuDefinition("public", "seminars", "سمینارها", "/seminars", "✦", 60),
            new MenuDefinition("public", "gallery", "گالری", "/gallery", "▦", 70),
            new MenuDefinition("public", "articles", "مقالات", "/articles", "▥", 80),
            new MenuDefinition("admin", "dashboard", "داشبورد", "/App/Index", "⌂", 10, "rts.dashboard.view"),
            new MenuDefinition("admin", "content", "محتوای وبسایت", "/App/Content", "▤", 20, "rts.content.manage"),
            new MenuDefinition("admin", "users", "کاربران و دسترسی", "/App/Users/Index", "◉", 30, "rts.users.manage"),
            new MenuDefinition("admin", "security", "امنیت و لاگ‌ها", "/App/Security", "◈", 40, "rts.security.view")
        };

        foreach (var definition in definitions)
        {
            var item = db.Set<MenuItem>().SingleOrDefault(menu =>
                menu.ApplicationKey == ApplicationKey &&
                menu.Area == definition.Area &&
                menu.Key == definition.Key);

            if (item is null)
            {
                item = db.Set<MenuItem>().Add(new MenuItem
                {
                    ApplicationKey = ApplicationKey,
                    Area = definition.Area,
                    Key = definition.Key,
                    Title = definition.Title,
                    Url = definition.Url,
                    Icon = definition.Icon,
                    SortOrder = definition.SortOrder,
                    Enabled = true
                }).Entity;
                db.Save();
            }
            else
            {
                item.Title = definition.Title;
                item.Url = definition.Url;
                item.Icon = definition.Icon;
                item.SortOrder = definition.SortOrder;
                item.Enabled = true;
            }

            if (definition.PermissionKey is null || !permissions.TryGetValue(definition.PermissionKey, out var permission))
                continue;

            var linkExists = db.Set<MenuItemPermission>().Any(link =>
                link.MenuItemId == item.Id && link.PermissionId == permission.Id);

            if (!linkExists)
                db.Set<MenuItemPermission>().Add(new MenuItemPermission { MenuItemId = item.Id, PermissionId = permission.Id });
        }
    }

    private sealed record PermissionDefinition(string Key, string Title);
    private sealed record RoleDefinition(string Key, string Title, int? LegacyUserType);
    private sealed record MenuDefinition(string Area, string Key, string Title, string Url, string Icon, int SortOrder, string? PermissionKey = null);
}
