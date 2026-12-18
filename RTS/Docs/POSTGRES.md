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

## Database configuration

Connection settings come only from `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, and
`DB_PASSWORD`. For local development copy `.env.example` to `.env` and fill in the
values. In Coolify set these as runtime environment variables; environment values
have priority. Do not put database credentials in appsettings or Git.

## Migrations

تمام migrationها و `RtsDbContextModelSnapshot` باید در `Persistence/Migrations` و در Git باقی بمانند. برای هر تغییر جدید در مدل، migration تازه بسازید:

```powershell
dotnet ef migrations add MeaningfulChange --project Persistence\Persistence.csproj --startup-project RTS\RTS.csproj --output-dir Migrations
```

برای ساخت یا به‌روزرسانی ساختار پایگاه‌داده، migrationها را اعمال کنید:

```powershell
dotnet ef database update --project Persistence\Persistence.csproj --startup-project RTS\RTS.csproj
```

از حذف migrationهای قبلی یا `EnsureCreated` استفاده نکنید؛ تاریخچهٔ قبلی برای دیتابیس‌های موجود لازم است.

در هر Deploy، برنامه پیش از seedها فقط migrationهای جدید را خودکار اعمال می‌کند. مسیر اجرای برنامه عملیات مخرب و SQL تأییدنشده را رد می‌کند؛ جزئیات در COOLIFY.md است. دستور مستقیم EF بالا فقط برای مدیریت دستی است و این کنترل ایمنی را دور می‌زند.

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

`20261218164959_SeedSahandSuperAdmin` creates or updates `sahandmajidi` as an enabled
SysAdmin with display name سهند مجیدی. Only a fixed BCrypt hash is stored in the
migration. The generated password is delivered separately, outside the repository.
The migration deliberately updates an existing account with that exact username;
other accounts are unchanged. Startup does not create admins or reset passwords.

Startup applies this migration automatically once. The optional `superadmin-migration.sql` targets the
same database. It includes migration history guards and requires the previous 15
migrations. Subsequent runs skip this migration. Rollback preserves the account
because the previous password cannot be reconstructed. If this migration is rolled
back and later reapplied, it will reset the account to the initial password again.

The other content, menu, assessment and pricing seeders remain unchanged.
