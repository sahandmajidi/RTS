using Microsoft.EntityFrameworkCore;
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
            var db = scope.ServiceProvider.GetRequiredService<RtsDbContext>().Database;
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

            if (known.Length == 0 || !applied.SequenceEqual(known.Take(applied.Length)))
            {
                Console.Error.WriteLine("Migration history does not match this build. Check the database and image version.");
                return 1;
            }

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
                await db.MigrateAsync();
                Console.WriteLine("Migrations completed.");
            }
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

