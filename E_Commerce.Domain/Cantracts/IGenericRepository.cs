using E_Commerce.Domain.Cantracts.Specifications;

namespace E_Commerce.Domain.Cantracts
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {

        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey> specifications );
        Task<TEntity> GetByIdAsync(TKey id);
        Task<TEntity> GetByIdAsync(ISpecifications<TEntity,TKey> specifications);
        Task<int> CountAsync(ISpecifications<TEntity,TKey> specifications);
        Task AddAsync(TEntity entity);
        void UpdateAsync(TEntity entity);
        void RemoveAsync(TEntity  entity);
    }
}
