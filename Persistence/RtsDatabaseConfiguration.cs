using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Persistence;

public static class RtsDatabaseConfiguration
{
    public static void AddLocalEnvironment(IConfigurationBuilder builder, string startDirectory)
    {
        for (var directory = new DirectoryInfo(startDirectory); directory is not null; directory = directory.Parent)
        {
            if (!File.Exists(Path.Combine(directory.FullName, "RTS.sln"))) continue;
            AddFile(builder, Path.Combine(directory.FullName, ".env"));
            AddFile(builder, Path.Combine(directory.FullName, "RTS", ".env"));
            return;
        }
        AddFile(builder, Path.Combine(startDirectory, ".env"));
    }

    private static void AddFile(IConfigurationBuilder builder, string path)
    {
        if (!File.Exists(path)) return;
        using var stream = File.OpenRead(path);
        var local = new ConfigurationBuilder().AddIniStream(stream).Build();
        builder.AddInMemoryCollection(local.AsEnumerable()
            .Select(pair => new KeyValuePair<string, string?>(pair.Key.Replace("__", ":"), pair.Value)));
    }

    public static string GetConnectionString(IConfiguration configuration)
    {
        string Required(string key) => !string.IsNullOrWhiteSpace(configuration[key])
            ? configuration[key]!
            : throw new InvalidOperationException($"Set {key} in .env or the application's runtime environment.");
        if (!int.TryParse(configuration["DB_PORT"] ?? "5432", out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("DB_PORT must be between 1 and 65535.");
        return new NpgsqlConnectionStringBuilder
        {
            Host = Required("DB_HOST"), Port = port,
            Database = Required("DB_NAME"), Username = Required("DB_USER"),
            Password = Required("DB_PASSWORD"),
            GssEncryptionMode = GssEncryptionMode.Disable
        }.ConnectionString;
    }
}
