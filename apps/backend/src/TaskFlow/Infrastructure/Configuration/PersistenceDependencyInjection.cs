using DbUp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Interfaces;
using TaskFlow.Infrastructure.Persistence.Database;
using TaskFlow.Infrastructure.Persistence.Repositories;

namespace TaskFlow.Infrastructure.Configuration;

/// <summary>Registers Persistence services and runs DbUp database migrations.</summary>
public static class PersistenceDependencyInjection
{
    /// <summary>
    ///   Registers <see cref="INpgsqlConnectionFactory"/>, <see cref="IUserRepository"/>,
    ///   <see cref="ITaskRepository"/>, and runs pending SQL migrations via DbUp.
    /// </summary>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is required.");

        services.AddSingleton<INpgsqlConnectionFactory>(
            new NpgsqlConnectionFactory(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        RunMigrations(connectionString);

        return services;
    }

    private static void RunMigrations(string connectionString)
    {
        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(
                typeof(PersistenceDependencyInjection).Assembly,
                name => name.Contains("Migrations", StringComparison.Ordinal))
            .WithVariablesDisabled()
            .WithTransaction()
            .LogToConsole()
            .Build();

        var result = upgrader.PerformUpgrade();
        if (!result.Successful)
            throw new InvalidOperationException("Database migration failed.", result.Error);
    }
}
