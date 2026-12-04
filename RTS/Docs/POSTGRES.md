# PostgreSQL setup

پروژه RTS از PostgreSQL و provider رسمی `Npgsql.EntityFrameworkCore.PostgreSQL` استفاده می‌کند.

انتخاب provider در خود RTS انجام می‌شود؛ `Common` provider خاصی را به پروژه‌های مصرف‌کننده تحمیل نمی‌کند و registration آن با callback قابل پیکربندی است.

تمام timestampهای برنامه با UTC ذخیره می‌شوند تا با نوع `timestamp with time zone` در PostgreSQL سازگار باشند.

## Connection string

مقدار پیش‌فرض در `appsettings.json` قرار دارد، اما رمز واقعی را در فایل commit نکنید. برای توسعه‌ی محلی می‌توانید مقدار را با environment variable جایگزین کنید:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=YOUR_PASSWORD"
```

یا از User Secrets استفاده کنید:

```powershell
dotnet user-secrets init --project RTS\RTS.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=YOUR_PASSWORD" --project RTS\RTS.csproj
```

## Migrations

برای ساخت migration اولیه:

```powershell
dotnet ef migrations add InitialPostgres --project Persistence\Persistence.csproj --startup-project RTS\RTS.csproj --output-dir Migrations
```

برای ساخت یا به‌روزرسانی schema دیتابیس:

```powershell
dotnet ef database update --project Persistence\Persistence.csproj --startup-project RTS\RTS.csproj
```

Migrationها عمداً به‌صورت خودکار هنگام startup اجرا نمی‌شوند تا در production کنترل استقرار schema دست تیم باقی بماند.

## First administrator

پس از اجرای migration، برای ساخت اولین مدیر سیستم می‌توانید seed اختیاری را فقط برای همان اجرای اولیه فعال کنید. اگر جدول `Users` خالی نباشد، seed کاربر دیگری ایجاد نمی‌کند:

```powershell
$env:AdminSeed__Enabled = "true"
$env:AdminSeed__Username = "admin"
$env:AdminSeed__FullName = "مدیر سیستم"
$env:AdminSeed__Password = "A-strong-password-123"
dotnet run --project RTS\RTS.csproj
```

بعد از ساخته‌شدن کاربر، `AdminSeed__Enabled` را خاموش یا حذف کنید. رمز عبور را در فایل تنظیمات یا Git قرار ندهید. سرویس‌های مدیریت کاربران در `Common` قوانین رمز عبور را اعمال می‌کنند: حداقل ۸ کاراکتر، یک حرف بزرگ و یک عدد.
