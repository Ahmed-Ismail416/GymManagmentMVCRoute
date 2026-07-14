using GymManagment.DAL.Data;
using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;

namespace GymManagment.BLL
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedDataBaseAsync(this WebApplication app)
        {
            //seeding data for plan in startup
            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var dbcontext = scope.ServiceProvider.GetService<GymDbContext>();
            var pendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation("Applying pending migrations...");
                await dbcontext.Database.MigrateAsync();
            }
            string? folderRoot = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await Seeding.SeedAsync(dbcontext, folderRoot, logger);
            await IdentityDataSeeding.IdentitySeddingAsync(roleManager, userManager, logger);
            logger.LogInformation("Database migration and seeding completed successfully.");
        }
    }
}
