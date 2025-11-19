using AIN.Core.Entities;
using AIN.Core.RepositoryContract;
using AIN.Core.Specification;
using Microsoft.EntityFrameworkCore;

namespace AIN.Infrastructure.Data.Repository
{
    public class GenericRepository<TEntity, TKey>(AINDbContext _dbContext) : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public async Task<IReadOnlyList<TEntity>> GetAllAsync(bool WithTracking = false)
                   => WithTracking? await _dbContext.Set<TEntity>().ToListAsync() : await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
      
        public async Task<TEntity?> GetEntityAsync(TKey id)
                   => await _dbContext.Set<TEntity>().FindAsync(id);
        
        public async Task<IReadOnlyList<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity, TKey> spec)
        {
            return await ApplySpecification(spec).AsNoTracking().ToListAsync();
        }

        private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity, TKey> spec)
        {
            return SpecificationEvaluator<TEntity, TKey>.GetQuery(_dbContext.Set<TEntity>(), spec);
        }

        public async Task<TEntity?> GetEntityWithSpecs(ISpecification<TEntity, TKey> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
        }

        public async Task AddAsync(TEntity entity)
                     => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity)
                    => _dbContext.Set<TEntity>().Update(entity);
        public void Delete(TEntity entity)
                    => _dbContext.Set<TEntity>().Remove(entity);
    }
}
