using Microsoft.EntityFrameworkCore;
using ViajaYa.Data;

namespace ViajaYa.Tests;

internal static class TestDatabaseConfig
{
    public static DbContextOptions<ApplicationDbContext> CreateOptions(out string dbName)
    {
        dbName = $"ViajaYaTests_{Guid.NewGuid():N}";
        var envConn = Environment.GetEnvironmentVariable("TEST_CONNECTION_STRING");

        var connectionString = !string.IsNullOrWhiteSpace(envConn)
            ? ReplaceDatabaseName(envConn, dbName)
            : $"Server=(localdb)\\MSSQLLocalDB;Database={dbName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        return new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;
    }

    private static string ReplaceDatabaseName(string connectionString, string newDbName)
    {
        var parts = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].TrimStart().StartsWith("Database=", StringComparison.OrdinalIgnoreCase))
            {
                parts[i] = $"Database={newDbName}";
            }
        }
        return string.Join(";", parts) + ";";
    }
}