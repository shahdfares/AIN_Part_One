using AIN.Core.Entities;
using AIN.Core.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.RepositoryContract
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(bool WithTracking = false);
        Task<IReadOnlyList<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity, TKey> spec);
        Task<TEntity?> GetEntityWithSpecs(ISpecification<TEntity, TKey> spec);
        Task<TEntity?> GetEntityAsync(TKey id);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
