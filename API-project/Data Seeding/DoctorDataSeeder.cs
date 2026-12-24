using System.Text.Json;
using System.Text.Json.Serialization;
using API_project.Contexts;
using API_project.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_project.Data_Seeding
{
    public static class DoctorDataSeeder
    {
        public static async Task SeedAsync(
            DoctorDbContext dbContext,
            string filePath,
            ILogger logger,
            CancellationToken ct = default)
        {
            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(filePath, "doctors.json");
                dbContext.Doctors.AddRange(doctors);
                logger.LogInformation("Seeding {Count} doctors", doctors.Count);
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed File Not Found: {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
