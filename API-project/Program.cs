
using API_project.Contexts;
using API_project.Profiles;
using API_project.Repositories.Classess;
using API_project.Repositories.Interfaces;
using API_project.Services.Classess;
using API_project.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            #region Services
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped<IClinicService, ClinicService>();
            #endregion

            var app = builder.Build();
            app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
               // app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
               
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
