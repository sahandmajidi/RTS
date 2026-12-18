using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence;

public sealed class RtsDbContextFactory : IDesignTimeDbContextFactory<RtsDbContext>
{
    public RtsDbContext CreateDbContext(string[] args)
    {
        var builder = new ConfigurationBuilder();
        RtsDatabaseConfiguration.AddLocalEnvironment(builder, Directory.GetCurrentDirectory());
        builder.AddEnvironmentVariables();
        var connectionString = RtsDatabaseConfiguration.GetConnectionString(builder.Build());
        return new RtsDbContext(new DbContextOptionsBuilder<RtsDbContext>()
            .UseNpgsql(connectionString).Options);
    }
}
