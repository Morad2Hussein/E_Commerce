

using System.Linq.Expressions;

namespace E_Commerce.Domain.Cantracts.Specifications
{
    public interface ISpecifications<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        #region IncludeExpressions
        // using set to allow adding include expressions in the constructor of derived classes and changing the collection itself is not allowed
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; }
        #endregion
        #region Criteria Expessions
        public Expression<Func<TEntity,bool>> Criteria { get; }
        #endregion
        #region Sorting 
        public Expression<Func<TEntity,object>> OrderBy { get; }                       
        public Expression <Func<TEntity,object>> OrderByDescending { get; }
        #endregion
        #region Paginations
        public int Sikp { get; }
        public int Take { get; }
        public bool IsPaginated { get; }
        #endregion
    }
}
