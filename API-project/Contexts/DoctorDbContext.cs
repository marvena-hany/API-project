using  API_project.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace  API_project.Contexts
{
    public class DoctorDbContext:DbContext
    {
        public DoctorDbContext(DbContextOptions<DoctorDbContext> options):base(options)
                {
                    
                }
        public DbSet<Doctor> Doctors { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
