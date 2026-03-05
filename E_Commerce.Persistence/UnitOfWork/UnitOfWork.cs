using E_Commerce.Persistence.Repositries;
namespace E_Commerce.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbcontext;
        private readonly Dictionary<Type, object> _repositories=[] ;
        public UnitOfWork(StoreDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var  TypeofRepository = typeof(TEntity);
            if(_repositories.TryGetValue(TypeofRepository, out object? repository))
                return (IGenericRepository<TEntity, TKey>)repository;
            var  newRepository = new GenericRepository<TEntity, TKey>(_dbcontext);
            _repositories[TypeofRepository] = newRepository;
            return newRepository;

        }

        public async Task<int> SaveChangesAsync() => await _dbcontext.SaveChangesAsync();
    }
}
