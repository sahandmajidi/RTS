using Entities.Common.Security;
using Entities.Common.Users;
using Microsoft.Extensions.Configuration;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsAdminSeeder
{
    public static void Seed(IDb db, IConfiguration configuration)
    {
        if (!bool.TryParse(configuration["AdminSeed:Enabled"], out var enabled) || !enabled)
            return;

        var username = configuration["AdminSeed:Username"]?.Trim();
        var password = configuration["AdminSeed:Password"];
        var fullName = configuration["AdminSeed:FullName"]?.Trim();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("AdminSeed:Username and AdminSeed:Password are required when AdminSeed:Enabled is true.");

        var admin = new User
        {
            Username = username,
            Password = HashPassword.Hash(username, password),
            FullName = string.IsNullOrWhiteSpace(fullName) ? "مدیر سیستم" : fullName,
            Enabled = true,
            UserType = UserType.SysAdmin
        };

        var existing = db.Set<User>().SingleOrDefault(user => user.Username == username);
        if (existing is null)
        {
            db.Set<User>().Add(admin);
        }
        else
        {
            existing.Password = admin.Password;
            existing.FullName = admin.FullName;
            existing.Enabled = true;
            existing.UserType = UserType.SysAdmin;
        }

        db.Save();
    }
}
