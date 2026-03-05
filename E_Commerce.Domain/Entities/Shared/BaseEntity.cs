

namespace E_Commerce.Domain.Entities.Shared
{
    public abstract class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default!;
    }
}
