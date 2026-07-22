using DbUp;

namespace SmartCity.DeviceService.Data;

/// <summary>
/// Exécute les scripts SQL embarqués au démarrage, de façon idempotente et transactionnelle,
/// équivalent direct de Flyway côté service Java d'origine.
/// </summary>
public static class DatabaseMigrator
{
    public static void Migrate(string connectionString)
    {
        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(typeof(DatabaseMigrator).Assembly)
            .LogToConsole()
            .Build();

        var result = upgrader.PerformUpgrade();

        if (!result.Successful)
        {
            throw new InvalidOperationException(
                $"Database migration failed: {result.Error?.Message}", result.Error);
        }
    }
}
