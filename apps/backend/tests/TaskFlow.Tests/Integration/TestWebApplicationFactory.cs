using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace TaskFlow.Tests.Integration;

/// <summary>Custom WebApplicationFactory for integration tests with test-specific configuration.</summary>
public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "ConnectionStrings:Postgres", "postgresql://test:test@localhost:5432/taskflow_test" },
                { "Jwt:Issuer", "TaskFlow" },
                { "Jwt:Audience", "TaskFlow.Clients" },
                { "Jwt:SecretKey", "test-secret-key-that-is-long-enough-for-jwt" },
            })
            .Build();

        builder.ConfigureAppConfiguration((context, cb) =>
        {
            cb.AddConfiguration(config);
        });
    }
}
