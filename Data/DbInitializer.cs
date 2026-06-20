using Bookify.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<BookifyDbContext>>();

            try
            {
                var context = services.GetRequiredService<BookifyDbContext>();

                // =====================================================
                // APPLY ANY PENDING MIGRATIONS
                // =====================================================
                if (context.Database.GetPendingMigrations().Any())
                {
                    logger.LogInformation(
                        "Applying pending migrations...");

                    context.Database.Migrate();

                    logger.LogInformation(
                        "Migrations applied successfully.");
                }

                // =====================================================
                // SEED DATA
                // =====================================================
                logger.LogInformation("Seeding database...");

                SeedData.Seed(context);

                logger.LogInformation("Database seeding complete.");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "An error occurred while initializing the database.");
            }
        }
    }
}