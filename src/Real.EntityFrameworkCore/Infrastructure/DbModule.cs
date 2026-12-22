using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Real.Data;

namespace Real.Infrastructure;

public static class DbModule
{
    public static DbContextOptionsBuilder UseSeedData(this DbContextOptionsBuilder optionsBuilder)
    {
        return optionsBuilder.UseSeeding((context, seed) =>
        {
            var db = (RealDbContext)context;

            if (db.Financas.Any())
            {
                return;
            }

            SeedData.SeedCenario1(db);

            db.SaveChanges();
        });
    }

    public static void EnsureDatabaseExists(this IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<RealDbContext>();
            var logger = scopedServices.GetRequiredService<ILogger<RealDbContext>>();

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
}
