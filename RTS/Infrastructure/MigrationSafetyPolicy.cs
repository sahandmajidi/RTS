using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace RTS.Infrastructure;

internal static class MigrationSafetyPolicy
{
    // Reviewed, immutable SQL exceptions: legacy copy refresh and the one-time admin setup.
    // A changed statement or a new SQL migration is blocked until explicitly reviewed.
    private static readonly IReadOnlyDictionary<string, string> ReviewedSql = new Dictionary<string, string>
    {
        ["20261205093901_RefreshPersianPublicWebsiteContent"] = "E7D40AA713C50374DCD3C738BAC1E453919599557DE8DDB210309585108096BA",
        ["20261218164959_SeedSahandSuperAdmin"] = "A034F70F7578F5E60A078F062D2D1511F7A4B10E0AE86F6731C187C5F7BF06BA"
    };

    public static void ValidateHistory(string[] known, string[] applied)
    {
        if (known.Length == 0 || !applied.SequenceEqual(known.Take(applied.Length)))
            throw new InvalidOperationException("Migration history does not match this build. Refusing automatic rollback or schema initialization.");
    }

    public static void Validate(string migrationId, IReadOnlyList<MigrationOperation> operations)
    {
        foreach (var operation in operations)
        {
            var allowed = !operation.IsDestructiveChange && operation is
                (CreateTableOperation or AddColumnOperation or CreateIndexOperation or
                 AddForeignKeyOperation or AddPrimaryKeyOperation or AddUniqueConstraintOperation or
                 AddCheckConstraintOperation or EnsureSchemaOperation or CreateSequenceOperation or
                 RenameTableOperation or RenameColumnOperation or RenameIndexOperation or InsertDataOperation);

            if (operation is SqlOperation sql && !sql.SuppressTransaction && !sql.IsDestructiveChange)
            {
                var fingerprint = Convert.ToHexString(SHA256.HashData(
                    Encoding.UTF8.GetBytes(sql.Sql.Replace("\r\n", "\n").Trim())));
                allowed = ReviewedSql.TryGetValue(migrationId, out var reviewed) && fingerprint == reviewed;
            }

            if (!allowed)
                throw new InvalidOperationException($"Migration {migrationId} contains blocked operation {operation.GetType().Name}. " +
                    "No pending migrations were applied. Use an additive migration that preserves data, or review the operation explicitly.");
        }
    }
}
