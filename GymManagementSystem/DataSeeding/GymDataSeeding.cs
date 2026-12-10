using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace GymManagementSystem.DataSeeding
{
    public static class GymDataSeeding
    {

        public static async Task SeedDataAsync(GymDbContext dbContext, string SeedFolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync())
                {
                    var plans = LoadeDataFromJson<Plan>("Plans.json", SeedFolderPath);

                    if(plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation("Seeding Plans data completed successfully.");
                    }
                }


                if(dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync();
                }
             
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
                throw; // Rethrow the exception to be handled by the caller if necessary
            }
        }

        private static List<T> LoadeDataFromJson<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if(!File.Exists(filePath))
                throw new FileNotFoundException($"File {fileName} not found in {folderPath}");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];


        }
    }
}
