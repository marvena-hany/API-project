using API_project.Contexts;
using API_project.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace API_project.Data_Seeding
{
    public static  class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string filepath,ILogger logger,CancellationToken ct=default)
        {
            if(!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filepath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation("Seeding :{Count} clinics", clinics.Count);

            }
            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);

        }
        private static List<T>LoadFromJson<T>(string folder,string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed File Not Found");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
