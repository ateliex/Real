using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Real.Data;

namespace Real.Infrastructure;

public static class DbModule
{
    public static void EnsureDatabaseExists(this IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<RealDbContext>();
            var logger = scopedServices.GetRequiredService<ILogger<RealDbContext>>();

            ThrowIfOutdated(db.Database);

            logger.LogDebug("Starting database migration");

            try
            {
                db.Database.Migrate();

                logger.LogDebug("Database migration finished");

                //Utilities.InitializeDbForTests(db);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred migrating the database" +
                    "Error: {Message}", ex.Message);
            }
        }
    }

    private static void ThrowIfOutdated(DatabaseFacade database)
    {
        var unknownMigrations = database.GetAppliedMigrations().Except(database.GetMigrations());

        if (unknownMigrations.Any())
        {
            throw new OutdatedDatabaseException(database.GetDbConnection().DataSource);
        }
    }
}
