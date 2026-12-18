using Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Common.Users;

public class AppSessionConfig : IEntityTypeConfiguration<AppSession>
{
    public void Configure(EntityTypeBuilder<AppSession> builder)
    {
        // --- تنظیمات فیلدها ---

        // کلید سشن (کوکی) نباید نال باشد و طولش محدود است
        builder.Property(s => s.Key)
            .HasMaxLength(100)
            .IsRequired();

        // اطلاعات مرورگر کاربر ممکن است طولانی باشد
        builder.Property(s => s.Agent)
            .HasMaxLength(500);

        // آدرس آی‌پی (IPv6 ممکن است طولانی شود)
        builder.Property(s => s.Host)
            .HasMaxLength(100);

        // اطلاعات اضافه (معمولا JSON است)
        builder.Property(s => s.ExtraInfo)
            .HasMaxLength(2000); // فضای کافی برای جیسون کوچک

        // --- تنظیمات ایندکس‌ها ---

        // 1. جستجوی اصلی ما روی Key است (آیا این کوکی معتبر است؟)
        // پس حتما باید Unique Index باشد.
        builder.HasIndex(s => s.Key).IsUnique();

        // 2. برای پاکسازی سشن‌های منقضی شده (Cleanup Job)
        // کوئری معمولاً این است: Delete Where LastAccess < 30 days ago
        // پس روی LastAccess ایندکس می‌گذاریم تا دیتابیس کند نشود.
        builder.HasIndex(s => s.LastAccess);

        // اگر می‌خواهید بدانید چه کسانی الان لاگین هستند (Active Users)
        // می‌توان روی Authenticated هم ایندکس گذاشت، اما معمولاً ضروری نیست.
    }
}