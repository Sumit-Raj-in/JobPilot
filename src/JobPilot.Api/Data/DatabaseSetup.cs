using Microsoft.EntityFrameworkCore;

namespace JobPilot.Api.Data;

public static class DatabaseSetup
{
    public const string ConnectionStringName = "Default";

    // Creates the database (if needed) and applies any pending migrations at startup.
    // Fine for a single instance; a multi-instance setup would run migrations as a separate deploy step.
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        if (string.IsNullOrWhiteSpace(app.Configuration.GetConnectionString(ConnectionStringName)))
        {
            throw new InvalidOperationException(
                $"Connection string 'ConnectionStrings:{ConnectionStringName}' is not set. " +
                "See README.md > Local setup.");
        }

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }
}
