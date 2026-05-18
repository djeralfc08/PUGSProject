using AuthService.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Extensions;

public static class DatabaseExtensions
{
    public static async Task EnsureDatabaseReadyAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            if (!await db.Database.CanConnectAsync())
            {
                logger.LogCritical(
                    "Cannot connect to the database. Verify SQL Server is running and the connection string in appsettings.json.");
                throw new InvalidOperationException("Database connection failed.");
            }

            logger.LogInformation("Database connection successful.");

            if (app.Environment.IsDevelopment())
            {
                await db.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied.");
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            logger.LogCritical(ex, "Database startup check failed.");
            throw;
        }
    }
}
