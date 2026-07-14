using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data
{
    public static class Seeding
    {
        public static async Task SeedAsync(GymDbContext context, string folderPath,ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await context.plans.AnyAsync())
                {
                    var plans = await LoadDataFromJsonFile(folderPath, "Plans.json", ct);
                    if (plans != null && plans.Any())
                    {
                        await context.plans.AddRangeAsync(plans);

                        logger.LogInformation("Seeded {Count} plans from JSON file.", plans.Count);
                    }
                    if (context.ChangeTracker.HasChanges())
                    {
                        await context.SaveChangesAsync();
                    }
                    else
                    {
                        logger.LogInformation("Plans Already Seede");
                    }
                }
            }
            catch
            {
                logger.LogError("An error occurred while seeding plans from JSON file.");
                return;
            }
        }

        private static async Task<List<Plan>> LoadDataFromJsonFile(string folderPath,string filename, CancellationToken ct)
        {
            var file = Path.Combine(folderPath, filename);
            if (!File.Exists(file))
            {
                // Handle the case where the file does not exist
                throw new FileNotFoundException($"The file '{file}' was not found.");
            }
            var data = await File.ReadAllTextAsync(file, ct);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var jsonData = JsonSerializer.Deserialize<List<Plan>>(data, options) ?? [];
            return jsonData;
        }
    }
}
