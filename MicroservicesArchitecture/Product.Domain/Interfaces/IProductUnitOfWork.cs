using Shared.Common.Interfaces;

namespace Product.Domain.Interfaces
{
    public interface IProductUnitOfWork : IUnitOfWork
    {
        IProductRepository Products { get; }
        IRepository<Entities.Category> Categories { get; }
        IRepository<Entities.ProductAudit> ProductAudits { get; }
    }
}