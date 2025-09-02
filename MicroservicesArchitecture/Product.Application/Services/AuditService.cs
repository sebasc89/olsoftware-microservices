using Product.Domain.Entities;
using Product.Domain.Interfaces;

namespace Product.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public AuditService(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CreateAuditAsync(
            Guid productId,
            string action,
            string oldValues,
            string newValues,
            string changedBy,
            CancellationToken cancellationToken = default)
        {
            var audit = new ProductAudit
            {
                ProductId = productId,
                Action = action,
                OldValues = oldValues,
                NewValues = newValues,
                ChangedBy = changedBy
            };

            await _unitOfWork.ProductAudits.AddAsync(audit, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}