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

        if (db.Query<User>().Any())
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

        db.Set<User>().Add(admin);
        db.Save();
    }
}
