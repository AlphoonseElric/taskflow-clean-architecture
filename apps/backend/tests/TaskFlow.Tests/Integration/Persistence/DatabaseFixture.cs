using DbUp;
using TaskFlow.Infrastructure.Configuration;
using TaskFlow.Infrastructure.Persistence.Database;
using Testcontainers.PostgreSql;

namespace TaskFlow.Tests.Integration.Persistence;

/// <summary>Wires the "Database" xUnit collection to the shared <see cref="DatabaseFixture"/>.</summary>
[CollectionDefinition("Database")]
public sealed class DatabaseCollectionDefinition : ICollectionFixture<DatabaseFixture> { }

public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithDatabase("taskflow_test")
        .WithUsername("test")
        .WithPassword("test")
        .Build();

    public INpgsqlConnectionFactory ConnectionFactory { get; private set; } = default!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        ConnectionFactory = new NpgsqlConnectionFactory(_container.GetConnectionString());
        RunMigrations(_container.GetConnectionString());
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    private static void RunMigrations(string connectionString)
    {
        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(
                typeof(PersistenceDependencyInjection).Assembly,
                name => name.Contains("Migrations", StringComparison.Ordinal))
            .WithTransaction()
            .Build();

        var result = upgrader.PerformUpgrade();
        if (!result.Successful)
            throw new InvalidOperationException("Database migration failed.", result.Error);
    }
}
