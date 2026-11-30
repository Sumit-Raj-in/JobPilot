using JobPilot.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace JobPilot.Tests.Infrastructure;

// Starts the real API in memory against a throwaway Postgres database (one per test class).
public sealed class JobPilotFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string ConnectionStringVariable = "JOBPILOT_TEST_DB";

    private static readonly string? BaseConnectionString =
        Environment.GetEnvironmentVariable(ConnectionStringVariable);

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(BaseConnectionString);

    private readonly string _connectionString = new NpgsqlConnectionStringBuilder(BaseConnectionString)
    {
        Database = $"jobpilot_test_{Guid.NewGuid():N}",
    }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting($"ConnectionStrings:{DatabaseSetup.ConnectionStringName}", _connectionString);

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (IsConfigured)
        {
            using var scope = Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
        }

        await base.DisposeAsync();
    }
}

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (!JobPilotFactory.IsConfigured)
        {
            Skip = $"Set {JobPilotFactory.ConnectionStringVariable} to a Postgres connection string to run integration tests.";
        }
    }
}
