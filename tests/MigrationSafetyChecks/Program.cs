using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Persistence;
using RTS.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Entities.Common.Users;
using MigrationCommand = RTS.Infrastructure.MigrationCommand;

using var context = new RtsDbContext(new DbContextOptionsBuilder<RtsDbContext>()
    .UseNpgsql("Host=127.0.0.1;Port=1;Database=not_used;Username=not_used;Password=not_used").Options);
var assembly = context.GetService<IMigrationsAssembly>();
var known = assembly.Migrations.Keys.ToArray();
MigrationSafetyPolicy.ValidateHistory(known, []);
MigrationSafetyPolicy.ValidateHistory(known, known[..15]);
MigrationSafetyPolicy.ValidateHistory(known, known);
Reject(() => MigrationSafetyPolicy.ValidateHistory(known, [known[1]]));
Reject(() => MigrationSafetyPolicy.ValidateHistory(known, [.. known, "20990101000000_Unknown"]));
Reject(() => MigrationSafetyPolicy.ValidateHistory([], []));

// Every existing migration must remain usable for both a fresh DB and upgrades.
foreach (var (id, type) in assembly.Migrations)
    MigrationSafetyPolicy.Validate(id, assembly.CreateMigration(type, context.Database.ProviderName!).UpOperations);

MigrationSafetyPolicy.Validate("future", [new AddColumnOperation { Name = "Optional", Table = "Users", ClrType = typeof(string), IsNullable = true }]);
MigrationSafetyPolicy.Validate("future", [new RenameColumnOperation { Table = "Users", Name = "Old", NewName = "New" }]);
MigrationOperation[] rejected = [
    new DropTableOperation { Name = "Users" },
    new DropColumnOperation { Table = "Users", Name = "Password" },
    new AlterColumnOperation { Table = "Users", Name = "Username", ClrType = typeof(string), MaxLength = 1 },
    new DeleteDataOperation { Table = "Users", KeyColumns = ["Id"], KeyValues = new object[,] { { 1 } } },
    new UpdateDataOperation { Table = "Users", KeyColumns = ["Id"], KeyValues = new object[,] { { 1 } }, Columns = ["Password"], Values = new object[,] { { "reset" } } },
    new SqlOperation { Sql = "TRUNCATE TABLE \"Users\"" },
    new AddColumnOperation { Name = "Flag", Table = "Users", ClrType = typeof(int), IsDestructiveChange = true }
];
foreach (var operation in rejected)
    Reject(() => MigrationSafetyPolicy.Validate("future", [operation]));

const string adminId = "20261218164959_SeedSahandSuperAdmin";
var admin = assembly.CreateMigration(assembly.Migrations[adminId], context.Database.ProviderName!);
var adminSql = ((SqlOperation)admin.UpOperations.Single()).Sql;
Reject(() => MigrationSafetyPolicy.Validate(adminId, [new SqlOperation { Sql = adminSql + "\nDELETE FROM \"Users\";" }]));
Reject(() => MigrationSafetyPolicy.Validate("future", [new SqlOperation { Sql = adminSql }]));
Reject(() => MigrationSafetyPolicy.Validate(adminId, [new SqlOperation { Sql = adminSql, SuppressTransaction = true }]));
Console.WriteLine($"Passed: {known.Length} existing migrations, history validation, destructive-operation rejection and SQL fingerprint checks. No database connection used.");

// Optional integration test: use ONLY a disposable empty database, never app DB_*.
if (args.Length == 1)
{
    await using var services = new ServiceCollection()
        .AddDbContext<RtsDbContext>(options => options.UseNpgsql(args[0]))
        .BuildServiceProvider();
    await using var scope = services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<RtsDbContext>();
    if ((await db.Database.GetAppliedMigrationsAsync()).Any())
        throw new Exception("Integration check requires a disposable empty database.");
    await db.GetService<IMigrator>().MigrateAsync("20261208133943_TircheCalculationRoundedAmounts");
    db.Set<User>().Add(new User { Username = "preservation-check", FullName = "Test", Password = "test-marker", Enabled = true });
    await db.SaveChangesAsync();
    if (await MigrationCommand.RunAsync(services, true) != 0) throw new Exception("First automatic migration failed.");
    var administrator = await db.Set<User>().SingleAsync(u => u.Username == "sahandmajidi");
    if (!administrator.Enabled || administrator.UserType != UserType.SysAdmin) throw new Exception("Admin seed failed.");
    administrator.Password = "changed-after-first-deploy";
    await db.SaveChangesAsync();
    if (await MigrationCommand.RunAsync(services, true) != 0) throw new Exception("Second startup failed.");
    db.ChangeTracker.Clear();
    if ((await db.Set<User>().SingleAsync(u => u.Username == "sahandmajidi")).Password != "changed-after-first-deploy")
        throw new Exception("Repeat deploy reset password.");
    if ((await db.Set<User>().SingleAsync(u => u.Username == "preservation-check")).Password != "test-marker")
        throw new Exception("Existing user changed.");
    if ((await db.Database.GetAppliedMigrationsAsync()).Count() != known.Length)
        throw new Exception("Unexpected migration history.");
    await db.Database.ExecuteSqlRawAsync("INSERT INTO \"__EFMigrationsHistory\" VALUES ('20990101000000_Unknown', '10.0.0')");
    if (await MigrationCommand.RunAsync(services, true) != 1) throw new Exception("Unknown history was accepted.");
    Console.WriteLine("Integration passed: upgrade from 15 migrations, preserve existing user, preserve changed admin password on repeat startup, reject unknown history.");
}

static void Reject(Action action)
{
    try { action(); }
    catch (InvalidOperationException) { return; }
    throw new Exception("Expected migration validation to reject this operation.");
}
