
using Microsoft.EntityFrameworkCore;


namespace E_Commerce.Persistence.Repositries
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
         public async Task AddAsync(TEntity entity) =>  await _dbContext.Set<TEntity>().AddAsync(entity);

        public async Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications)
        {
                  return await SpecificationsEvaluator.CreateQuery(_dbContext.Set<TEntity>().AsQueryable(), specifications).CountAsync();


        }

        #region Get All Products
        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications)
        {
           
            return await SpecificationsEvaluator.CreateQuery(_dbContext.Set<TEntity>().AsQueryable(), specifications).ToListAsync() ;
            
        }
        #endregion

        public async Task<TEntity> GetByIdAsync(TKey id) => await _dbContext.Set<TEntity>().FindAsync(id);

        public async Task<TEntity> GetByIdAsync(ISpecifications<TEntity, TKey> specifications)
        {
               return await SpecificationsEvaluator
                .CreateQuery(_dbContext.Set<TEntity>(), specifications)
                .FirstOrDefaultAsync();
        }

        public void RemoveAsync(TEntity entity)=> _dbContext.Set<TEntity>().Remove(entity);

        public void UpdateAsync(TEntity entity)=> _dbContext.Set<TEntity>().Update(entity);
    }
}
