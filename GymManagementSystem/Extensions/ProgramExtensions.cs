using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeddingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            //Explicit injection
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await(dbContext.Database.GetPendingMigrationsAsync()));
            if (pending.Count() > 0)
            {
                await dbContext.Database.MigrateAsync();
            }
            var folderseedpath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.SeedDataAsync(dbContext, folderseedpath, logger);

        }
    }
}
