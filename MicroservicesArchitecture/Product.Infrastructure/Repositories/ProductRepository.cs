using Microsoft.EntityFrameworkCore;
using Product.Domain.Interfaces;
using Product.Infrastructure.Persistence;
using Shared.Infrastructure.Persistence;

namespace Product.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository<Domain.Entities.Product>, IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Domain.Entities.Product> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);
        }

        public async Task<Domain.Entities.Product> GetWithCategoryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .Include(p => p.Category)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetLowStockProductsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Where(p => p.Stock <= p.MinimumStock && p.IsActive)
                .Include(p => p.Category)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsCodeUniqueAsync(string code, Guid? excludeProductId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Products.Where(p => p.Code == code);

            if (excludeProductId.HasValue)
                query = query.Where(p => p.Id != excludeProductId.Value);

            return !await query.AnyAsync(cancellationToken);
        }
    }
}