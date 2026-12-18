using Entities.Common.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Common.Users;

public class UserConfig : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // تنظیمات فیلدها
        builder.Property(i => i.Username).HasMaxLength(50).IsRequired();
        
        builder.Property(i => i.FullName).HasMaxLength(100).IsRequired();
        
        builder.Property(i => i.Email).HasMaxLength(100); // ایمیل ممکن است طولانی باشد
        builder.Property(i => i.Phone).HasMaxLength(20); // شماره تلفن با کد کشور
        
        // تنظیمات ایندکس‌ها (برای افزایش سرعت جستجو)
        
        // نام کاربری باید یکتا باشد (Unique)
        builder.HasIndex(i => i.Username).IsUnique();
        
        // ایمیل و تلفن معمولاً یکتا هستند (اگر بیزنس شما اجازه می‌دهد)
        builder.HasIndex(i => i.Email).IsUnique(); 
        builder.HasIndex(i => i.Phone).IsUnique();
        
        // ایندکس روی وضعیت (برای کوئری‌هایی مثل: همه کاربران فعال را بده)
        builder.HasIndex(i => i.Enabled);
        
        // ایندکس روی نوع کاربر
        builder.HasIndex(i => i.UserType);
        
        }
}