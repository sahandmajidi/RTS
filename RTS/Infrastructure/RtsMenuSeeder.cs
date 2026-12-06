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
            new PermissionDefinition("rts.roles.manage", "مدیریت نقش‌ها و مجوزها"),
            new PermissionDefinition("rts.marketing.manage", "مدیریت بازاریابی"),
            new PermissionDefinition("rts.finance.view", "مشاهده اطلاعات مالی"),
            new PermissionDefinition("rts.finance.manage", "مدیریت اطلاعات مالی"),
            new PermissionDefinition("rts.crm.manage", "مدیریت CRM")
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
            new RoleDefinition("sales-manager", "مدیر فروش", (int)UserType.SalesManager),
            new RoleDefinition("marketing-manager", "مدیر بازاریابی", (int)UserType.MarketingManager),
            new RoleDefinition("finance-manager", "مدیر مالی", (int)UserType.FinanceManager),
            new RoleDefinition("crm-specialist", "کارشناس CRM", (int)UserType.CrmSpecialist),
            new RoleDefinition("pricing-manager", "مدیر قیمت‌گذاری", (int)UserType.PricingManager),
            new RoleDefinition("event-manager", "مدیر رویدادها", (int)UserType.EventManager)
        };

        var newRoleKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var definition in roleDefinitions)
        {
            var role = db.Set<Role>().SingleOrDefault(item =>
                item.ApplicationKey == ApplicationKey && item.Key == definition.Key);

            if (role is null)
            {
                newRoleKeys.Add(definition.Key);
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
            ["sales-manager"] = ["rts.dashboard.view", "rts.assessment.view", "rts.assessments.manage", "rts.leads.manage"],
            ["marketing-manager"] = ["rts.dashboard.view", "rts.marketing.manage"],
            ["finance-manager"] = ["rts.dashboard.view", "rts.finance.view", "rts.finance.manage"],
            ["crm-specialist"] = ["rts.dashboard.view", "rts.crm.manage", "rts.leads.manage"]
        };

        foreach (var (roleKey, permissionKeys) in rolePermissions)
        {
            if (!newRoleKeys.Contains(roleKey) || !roles.TryGetValue(roleKey, out var role))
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

        if (roles.TryGetValue("sys-admin", out var systemAdministratorRole) &&
            permissions.TryGetValue("rts.roles.manage", out var roleManagementPermission) &&
            !db.Set<RolePermission>().Any(item =>
                item.RoleId == systemAdministratorRole.Id && item.PermissionId == roleManagementPermission.Id))
        {
            db.Set<RolePermission>().Add(new RolePermission
            {
                RoleId = systemAdministratorRole.Id,
                PermissionId = roleManagementPermission.Id
            });
        }

        SeedMenu(db, permissions);
        db.Save();

        foreach (var user in db.Set<User>().Where(item => item.UserType != UserType.Unknown).ToList())
        {
            var role = roles.Values.FirstOrDefault(item => item.LegacyUserType == (int)user.UserType);
            if (role is null)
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
            new MenuDefinition("public", "about", "درباره جمال رحیمی‌پور", "/about", "◌", 20),
            new MenuDefinition("public", "services", "خدمات منتورینگ", "/services", "◈", 30),
            new MenuDefinition("public", "price", "محاسبه قیمت تیرچه", "/price", "▤", 40),
            new MenuDefinition("public", "assessment", "ارزیابی کارخانه", "/assessment", "◎", 50),
            new MenuDefinition("public", "contact", "درخواست مشاوره", "/contact", "✉", 55),
            new MenuDefinition("public", "seminars", "سمینارهای صنعت تیرچه", "/seminars", "✦", 60),
            new MenuDefinition("public", "gallery", "گالری تجربه‌ها", "/gallery", "▦", 70),
            new MenuDefinition("public", "articles", "مقالات صنعت تیرچه", "/articles", "▥", 80),
            new MenuDefinition("admin", "dashboard", "داشبورد", "/App/Index", "⌂", 10, "rts.dashboard.view"),
            new MenuDefinition("admin", "content", "محتوای وبسایت", "/App/Content", "▤", 20, "rts.content.manage"),
            new MenuDefinition("admin", "articles-manage", "مدیریت مقالات", "/App/Content/Articles", "▥", 21, "rts.content.manage"),
            new MenuDefinition("admin", "gallery-manage", "مدیریت گالری", "/App/Content/Gallery", "▦", 22, "rts.content.manage"),
            new MenuDefinition("admin", "media-library", "کتابخانه رسانه", "/App/Content/Media", "◉", 23, "rts.content.manage"),
            new MenuDefinition("admin", "content-categories", "دسته‌بندی محتوا", "/App/Content/Categories", "⌁", 24, "rts.content.manage"),
            new MenuDefinition("admin", "pricing-rates", "نرخ‌های قیمت", "/App/Calculator/Prices", "◈", 26, "rts.pricing.manage"),
            new MenuDefinition("admin", "pricing-products", "تیرچه‌ها", "/App/Calculator/Products", "▤", 27, "rts.pricing.manage"),
            new MenuDefinition("admin", "pricing-zigzags", "نوع‌های زیگزاگ", "/App/Calculator/Zigzags", "⌁", 28, "rts.pricing.manage"),
            new MenuDefinition("admin", "pricing-history", "تاریخچه قیمت‌ها", "/App/Calculator/History", "◷", 29, "rts.pricing.manage"),
            new MenuDefinition("admin", "assessments", "ارزیابی‌های کارخانه", "/App/Assessments/Index", "◎", 30, "rts.assessments.manage"),
            new MenuDefinition("admin", "assessment-questions", "پرسشنامه ارزیابی", "/App/Assessments/Questions", "▦", 31, "rts.assessments.manage"),
            new MenuDefinition("admin", "crm", "درخواست‌ها و CRM", "/App/CRM/Index", "◉", 32, "rts.leads.manage"),
            new MenuDefinition("admin", "seminars-manage", "مدیریت سمینارها", "/App/Seminars/Index", "✦", 33, "rts.seminars.manage"),
            new MenuDefinition("admin", "seminar-speakers", "سخنران‌ها", "/App/Seminars/Speakers", "◉", 34, "rts.seminars.manage"),
            new MenuDefinition("admin", "seminar-registrations", "ثبت‌نام و حضور", "/App/Seminars/Registrations", "▤", 35, "rts.seminars.manage"),
            new MenuDefinition("admin", "access", "نقش‌ها و دسترسی‌ها", "/App/Access", "⚙", 36, "rts.roles.manage"),
            new MenuDefinition("admin", "users", "کاربران و دسترسی", "/App/Users/Index", "◉", 40, "rts.users.manage"),
            new MenuDefinition("admin", "security", "امنیت و لاگ‌ها", "/App/Security", "◈", 50, "rts.security.view")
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
