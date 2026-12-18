START TRANSACTION;
-- Run on the existing RTS database after the first 15 migrations.
DO $PRECHECK$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM "__EFMigrationsHistory"
        WHERE "MigrationId" = '20261208133943_TircheCalculationRoundedAmounts'
    ) THEN
        RAISE EXCEPTION 'Apply the previous RTS migrations before the superadmin migration.';
    END IF;
END $PRECHECK$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218164959_SeedSahandSuperAdmin') THEN
    INSERT INTO "Users" ("Username", "Password", "FullName", "Enabled", "UserType")
    VALUES ('sahandmajidi', '$2a$12$mT/LPi4inkFdTWPsFqNNRebOFnkUlSorH9SnKLRrX/DwzhkY1p3/e', 'سهند مجیدی', TRUE, 1)
    ON CONFLICT ("Username") DO UPDATE SET
        "Password" = EXCLUDED."Password",
        "FullName" = EXCLUDED."FullName",
        "Enabled" = EXCLUDED."Enabled",
        "UserType" = EXCLUDED."UserType";
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261218164959_SeedSahandSuperAdmin') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261218164959_SeedSahandSuperAdmin', '10.0.15');
    END IF;
END $EF$;
COMMIT;

