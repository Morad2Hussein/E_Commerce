using Microsoft.EntityFrameworkCore;
namespace E_Commerce.Persistence.Helper_Specifications
{
    internal static class SpecificationsEvaluator
    {
        #region Create Query
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> EntryPoint, 
            ISpecifications<TEntity,TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var Query = EntryPoint;
            if (specifications is not null)
            {
                if (specifications.Criteria is not null)
                {
                    Query = Query.Where(specifications.Criteria);
                }
                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                {
                    Query = specifications.IncludeExpressions
                        .Aggregate(Query, (current, includeExpression) => current.Include(includeExpression));
                }
                if (specifications.OrderBy is not null)
                {
                    Query = Query.OrderBy(specifications.OrderBy);
                }
                if (specifications.OrderByDescending is not null)
                {
                    Query = Query.OrderByDescending(specifications.OrderByDescending);
                }
                if (specifications.IsPaginated)
                {
                    Query = Query.Skip(specifications.Sikp).Take(specifications.Take);
                }

            }
            return Query;
        }
        #endregion
    }
}
