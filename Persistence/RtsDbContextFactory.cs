using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence;

/// <summary>
/// Creates the context for EF Core commands without requiring the web host to run.
/// The connection string can be supplied through ConnectionStrings__DefaultConnection.
/// </summary>
public sealed class RtsDbContextFactory : IDesignTimeDbContextFactory<RtsDbContext>
{
    public RtsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                               ?? "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=CHANGE_ME";

        var options = new DbContextOptionsBuilder<RtsDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new RtsDbContext(options);
    }
}
