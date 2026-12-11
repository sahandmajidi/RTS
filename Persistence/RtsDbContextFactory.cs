using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Persistence;

/// <summary>
/// Creates the context for EF Core commands without requiring the web host to run.
/// The connection string is read from environment variables, User Secrets, and
/// local appsettings files so EF commands use the same development credentials as the app.
/// </summary>
public sealed class RtsDbContextFactory : IDesignTimeDbContextFactory<RtsDbContext>
{
    public RtsDbContext CreateDbContext(string[] args)
    {
        var connectionString = ReadConnectionString()
                               ?? "Host=localhost;Port=5432;Database=rts;Username=postgres;Password=CHANGE_ME";

        var options = new DbContextOptionsBuilder<RtsDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new RtsDbContext(options);
    }

    private static string? ReadConnectionString()
    {
        var environmentConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (!string.IsNullOrWhiteSpace(environmentConnectionString))
            return environmentConnectionString;

        var userSecretsConnectionString = new ConfigurationBuilder()
            .AddUserSecrets<RtsDbContextFactory>(optional: true)
            .Build()
            .GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(userSecretsConnectionString))
            return userSecretsConnectionString;

        foreach (var path in GetConfigurationPaths())
        {
            if (!File.Exists(path))
                continue;

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings))
                continue;

            if (connectionStrings.TryGetProperty("DefaultConnection", out var connectionString) &&
                connectionString.ValueKind == JsonValueKind.String &&
                !string.IsNullOrWhiteSpace(connectionString.GetString()))
            {
                return connectionString.GetString();
            }
        }

        return null;
    }

    private static IEnumerable<string> GetConfigurationPaths()
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AddRoots(Directory.GetCurrentDirectory(), roots);
        AddRoots(AppContext.BaseDirectory, roots);

        foreach (var root in roots)
        {
            yield return Path.Combine(root, "appsettings.Local.json");
            yield return Path.Combine(root, "RTS", "appsettings.Local.json");
            yield return Path.Combine(root, "appsettings.Development.json");
            yield return Path.Combine(root, "RTS", "appsettings.Development.json");
            yield return Path.Combine(root, "appsettings.json");
            yield return Path.Combine(root, "RTS", "appsettings.json");
        }
    }

    private static void AddRoots(string? path, ISet<string> roots)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        var directory = new DirectoryInfo(Path.GetFullPath(path));
        while (directory is not null)
        {
            roots.Add(directory.FullName);
            directory = directory.Parent;
        }
    }
}
