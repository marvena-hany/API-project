using API_project.Contexts;
using API_project.Data_Seeding;
using Microsoft.EntityFrameworkCore;

namespace API_project
{
    public  static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DoctorDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<DoctorDbContext>>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pending.Count>0)
            {
                logger.LogInformation("Applying {Count} Pending Migrations", pending.Count);
                await dbContext.Database.MigrateAsync();
            }
            var filepath = Path.Combine(app.Environment.ContentRootPath, "Data Seeding", "Files");
            await DoctorDataSeeder.SeedAsync(dbContext, filepath, logger);

        }
    }
}


