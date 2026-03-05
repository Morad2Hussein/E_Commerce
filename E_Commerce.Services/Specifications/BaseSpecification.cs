
using System.Linq.Expressions;
namespace E_Commerce.Services.Specifications
{    public abstract class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        #region Criteria
        public Expression<Func<TEntity, bool>> Criteria { get; }
        protected BaseSpecification(Expression<Func<TEntity, bool>> criteriaExpession)
        {
            Criteria = criteriaExpession;
        }
        #endregion
        #region include
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);

        }
        #endregion

        #region Sorting
        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }

        

        protected void AddOrderBy (Expression<Func<TEntity,object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        protected void AddOrderByDescending(Expression<Func<TEntity,object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
        }

        #endregion
        #region Pagination
        public int Sikp         { get;private set; }
        public int Take         {get; private set;}
        public bool IsPaginated { get; private set; }

        protected void ApplyPagination (int PageSize , int PageIndex)
        {
            IsPaginated = true;
            Take = PageSize;
            Sikp = (PageIndex - 1) * PageSize;

        }

        #endregion
    } 

}
