# PostgreSQL setup

پروژه RTS از PostgreSQL و provider رسمی `Npgsql.EntityFrameworkCore.PostgreSQL` استفاده می‌کند.

انتخاب provider در خود RTS انجام می‌شود؛ `Common` provider خاصی را به پروژه‌های مصرف‌کننده تحمیل نمی‌کند و registration آن با callback قابل پیکربندی است.

تمام timestampهای برنامه با UTC ذخیره می‌شوند تا با نوع `timestamp with time zone` در PostgreSQL سازگار باشند.

## Create the database

در pgAdmin به سرور محلی وصل شوید، روی `Databases` راست‌کلیک کنید و دیتابیسی با نام زیر بسازید:

```text
rts
```

مقدار Owner را `postgres` قرار دهید.

## Connection string

تنظیمات اتصال توسعه در فایل `RTS/appsettings.Local.json` قرار می‌گیرد. این فایل عمداً در Git نادیده گرفته شده است تا رمز PostgreSQL وارد repository نشود. فایل نمونه در `RTS/appsettings.Local.example.json` قرار دارد.

مقدار `Password` در فایل `appsettings.Local.json` را با رمزی که هنگام نصب PostgreSQL تعیین کرده‌اید جایگزین کنید:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
  }
}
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

در همان فایل `RTS/appsettings.Local.json` بخش `AdminSeed` را تنظیم کنید. اگر جدول `Users` خالی نباشد، seed کاربر دیگری ایجاد نمی‌کند:

```json
"AdminSeed": {
  "Enabled": true,
  "Username": "admin",
  "FullName": "مدیر سیستم",
  "Password": "ChangeThisAdmin123!"
}
```

پس از اجرای موفق برنامه و ساخت کاربر، مقدار `Enabled` را به `false` تغییر دهید. سرویس‌های مدیریت کاربران در `Common` قوانین رمز عبور را اعمال می‌کنند: حداقل ۸ کاراکتر، یک حرف بزرگ و یک عدد.
