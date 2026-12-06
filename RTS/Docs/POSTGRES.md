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

برای توسعه می‌توان connection string و رمز seed مدیر را در User Secrets نگه داشت:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=YOUR_POSTGRES_PASSWORD" --project RTS\RTS.csproj
dotnet user-secrets set "AdminSeed:Password" "A_UNIQUE_LOCAL_PASSWORD" --project RTS\RTS.csproj
```

در production، مقدار `ConnectionStrings__DefaultConnection` را از secret store یا environment امن تزریق کنید. `appsettings.Development.json` و فایل نمونه هیچ رمز دیتابیسی واقعی ندارند. `RtsDbContextFactory` نیز ابتدا همین متغیر محیطی را برای فرمان‌های EF بررسی می‌کند.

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

برای تهیه فایل پشتیبان منطقی با فرمت custom، رمز را در command line قرار ندهید؛ از prompt امن PostgreSQL یا فایل `pgpass` با دسترسی محدود استفاده کنید:

```powershell
pg_dump --host localhost --port 5432 --username postgres --dbname rts --format custom --no-owner --no-privileges --file .\backups\rts.dump
```

فایل dump را رمزگذاری کنید و در مقصدی خارج از سرور برنامه نگه دارید. فایل‌های آپلودشده‌ی رسانه در `RTS/wwwroot/uploads/media` داخل dump دیتابیس نیستند؛ از آن پوشه نیز جداگانه نسخه پشتیبان بگیرید.

برای تمرین بازیابی، ابتدا یک دیتابیس خالی جدا بسازید؛ dump را روی دیتابیس عملیاتی آزمایش نکنید:

```powershell
createdb --host localhost --port 5432 --username postgres rts_restore_check
pg_restore --host localhost --port 5432 --username postgres --dbname rts_restore_check --no-owner --no-privileges --single-transaction .\backups\rts.dump
```

پس از بازیابی، migrationها و شمارش رکوردهای اصلی را بررسی کنید، برنامه را با connection string دیتابیس آزمایشی بالا بیاورید و مسیرهای عمومی و ورود مدیر را دستی مرور کنید. زمان‌بندی و مدت نگهداری نسخه‌ها را بر اساس نیاز عملیاتی تعیین کنید.

## First administrator

در همان فایل `RTS/appsettings.Local.json` بخش `AdminSeed` را تنظیم کنید. اگر جدول `Users` خالی نباشد، seed کاربر دیگری ایجاد نمی‌کند:

```json
"AdminSeed": {
  "Enabled": true,
  "Username": "admin",
  "FullName": "مدیر سیستم",
  "Password": "SET_A_UNIQUE_LOCAL_ADMIN_PASSWORD"
}
```

پس از اجرای موفق برنامه و ساخت کاربر، مقدار `Enabled` را به `false` تغییر دهید. سرویس‌های مدیریت کاربران در `Common` قوانین رمز عبور را اعمال می‌کنند: حداقل ۸ کاراکتر، یک حرف بزرگ و یک عدد.
