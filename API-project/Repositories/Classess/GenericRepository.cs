using API_project.Contexts;
using API_project.Entities;
using API_project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_project.Repositories.Classess
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity:BaseEntity
    {
        protected readonly ClinicDbContext _dbContext;
        protected readonly DbSet<TEntity> _Set;
      

        public GenericRepository(ClinicDbContext dbContext)
        {

            _dbContext = dbContext;
            _Set = dbContext.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async  Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
       => await _Set.AsNoTracking().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _Set.FindAsync([id], ct);

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
