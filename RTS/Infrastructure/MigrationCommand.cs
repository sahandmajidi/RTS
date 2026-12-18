using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Persistence;

namespace RTS.Infrastructure;

internal static class MigrationCommand
{
    public static async Task<int> RunAsync(IServiceProvider services, bool apply)
    {
        try
        {
            await using var scope = services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<RtsDbContext>();
            var db = context.Database;
            // Require an existing database even for the first migration.
            await db.OpenConnectionAsync();
            var connection = db.GetDbConnection();
            Console.WriteLine($"Database: {connection.Database} on {connection.DataSource}");

            var known = db.GetMigrations().ToArray();
            await using var check = connection.CreateCommand();
            check.CommandText = """SELECT to_regclass('"__EFMigrationsHistory"') IS NOT NULL""";
            var applied = await check.ExecuteScalarAsync() is true
                ? (await db.GetAppliedMigrationsAsync()).ToArray()
                : Array.Empty<string>();
            var pending = known.Except(applied).ToArray();
            Console.WriteLine($"Applied: {applied.Length}, pending: {pending.Length}");
            foreach (var id in applied)
                Console.WriteLine($"  Applied  {id}");
            foreach (var id in pending)
                Console.WriteLine($"  Pending  {id}");

            MigrationSafetyPolicy.ValidateHistory(known, applied);

            check.CommandText = applied.Length == 0
                ? """
                  SELECT EXISTS (
                      SELECT 1 FROM pg_catalog.pg_class c
                      JOIN pg_catalog.pg_namespace n ON n.oid = c.relnamespace
                      WHERE n.nspname <> 'information_schema' AND n.nspname !~ '^pg_'
                        AND c.relkind IN ('r', 'p', 'f', 'v', 'm', 'S')
                        AND c.relname <> '__EFMigrationsHistory'
                  )
                  """
                : "SELECT false";
            if (await check.ExecuteScalarAsync() is true)
            {
                Console.Error.WriteLine(applied.Length == 0
                    ? "Existing objects without migration history. Review the schema before initializing."
                    : "Migration history exists but an expected table is missing. Check the schema and search_path.");
                return 1;
            }

            if (apply && pending.Length > 0)
            {
                // Inspect the entire pending batch before allowing any schema/data changes.
                var assembly = context.GetService<IMigrationsAssembly>();
                foreach (var id in pending)
                {
                    var migration = assembly.CreateMigration(assembly.Migrations[id], db.ProviderName!);
                    MigrationSafetyPolicy.Validate(id, migration.UpOperations);
                }
                // EF/Npgsql manages its migration lock and transaction; never wrap in an outer transaction.
                await db.MigrateAsync();
                Console.WriteLine("Migrations completed.");
            }
            else if (apply)
                Console.WriteLine("Database is up to date; no migrations applied.");
            return 0;
        }
        catch (PostgresException ex)
        {
            Console.Error.WriteLine($"PostgreSQL {ex.SqlState}: {ex.MessageText}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Migration command failed: {ex.Message}");
        }
        return 1;
    }
}

