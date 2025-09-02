using Shared.Common.Interfaces;

namespace Product.Domain.Interfaces
{
    public interface IProductRepository : IRepository<Entities.Product>
    {
        Task<Entities.Product> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<Entities.Product> GetWithCategoryAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Entities.Product>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Entities.Product>> GetLowStockProductsAsync(CancellationToken cancellationToken = default);
        Task<bool> IsCodeUniqueAsync(string code, Guid? excludeProductId = null, CancellationToken cancellationToken = default);
    }
}
