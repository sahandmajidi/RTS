using Entities.Common.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Common.Authorization;

public sealed class RoleConfig : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(item => item.ApplicationKey).HasMaxLength(80).IsRequired();
        builder.Property(item => item.Key).HasMaxLength(120).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(500);
        builder.HasIndex(item => new { item.ApplicationKey, item.Key }).IsUnique();
        builder.HasIndex(item => new { item.ApplicationKey, item.LegacyUserType });
    }
}

public sealed class PermissionConfig : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.Property(item => item.ApplicationKey).HasMaxLength(80).IsRequired();
        builder.Property(item => item.Key).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Description).HasMaxLength(500);
        builder.HasIndex(item => new { item.ApplicationKey, item.Key }).IsUnique();
    }
}

public sealed class RolePermissionConfig : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasIndex(item => new { item.RoleId, item.PermissionId }).IsUnique();
        builder.HasOne<Role>().WithMany().HasForeignKey(item => item.RoleId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Permission>().WithMany().HasForeignKey(item => item.PermissionId).OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class UserRoleConfig : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasIndex(item => new { item.UserId, item.RoleId }).IsUnique();
        builder.HasOne<Entities.Common.Users.User>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Role>().WithMany().HasForeignKey(item => item.RoleId).OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class MenuItemConfig : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.Property(item => item.ApplicationKey).HasMaxLength(80).IsRequired();
        builder.Property(item => item.Area).HasMaxLength(40).IsRequired();
        builder.Property(item => item.Key).HasMaxLength(120).IsRequired();
        builder.Property(item => item.Title).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Url).HasMaxLength(300).IsRequired();
        builder.Property(item => item.Icon).HasMaxLength(80);
        builder.HasIndex(item => new { item.ApplicationKey, item.Area, item.Key }).IsUnique();
        builder.HasIndex(item => new { item.ApplicationKey, item.Area, item.ParentId, item.SortOrder });
        builder.HasOne<MenuItem>().WithMany().HasForeignKey(item => item.ParentId).OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class MenuItemPermissionConfig : IEntityTypeConfiguration<MenuItemPermission>
{
    public void Configure(EntityTypeBuilder<MenuItemPermission> builder)
    {
        builder.HasIndex(item => new { item.MenuItemId, item.PermissionId }).IsUnique();
        builder.HasOne<MenuItem>().WithMany().HasForeignKey(item => item.MenuItemId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Permission>().WithMany().HasForeignKey(item => item.PermissionId).OnDelete(DeleteBehavior.NoAction);
    }
}
