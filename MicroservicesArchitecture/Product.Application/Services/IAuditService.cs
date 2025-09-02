namespace Product.Application.Services
{
    public interface IAuditService
    {
        Task CreateAuditAsync(
            Guid productId,
            string action,
            string oldValues,
            string newValues,
            string changedBy,
            CancellationToken cancellationToken = default);
    }
}