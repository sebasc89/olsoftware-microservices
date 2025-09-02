using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Infrastructure.Repositories;
using Shared.Common.Interfaces;
using Shared.Infrastructure.Persistence;

namespace Product.Infrastructure.Persistence
{
    public class ProductUnitOfWork : BaseUnitOfWork, IProductUnitOfWork
    {
        private readonly ProductDbContext _context;
        private IProductRepository _products;
        private IRepository<Category> _categories;
        private IRepository<ProductAudit> _productAudits;

        public ProductUnitOfWork(ProductDbContext context) : base(context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IRepository<Category> Categories => _categories ??= new BaseRepository<Category>(_context);
        public IRepository<ProductAudit> ProductAudits => _productAudits ??= new BaseRepository<ProductAudit>(_context);
    }
}