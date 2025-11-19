using AIN.Core.Entities;
using AIN.Core.Specification;
using Microsoft.EntityFrameworkCore;

namespace AIN.Infrastructure
{
    public class SpecificationEvaluator <TEntity, TKey> where TEntity : BaseEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, ISpecification<TEntity, TKey> spec)
        {
            var query = inputQuery;     // _dbContext.Set<Product>()

            //Where
            if (spec.Criteria is { })  // P => P. Id == id 
                query = query.Where(spec.Criteria);

            

            //Include
            query = spec.Include.Aggregate(query, (currentQuery, inputExpression) => currentQuery.Include(inputExpression));

            return query;
        }
    }
}

