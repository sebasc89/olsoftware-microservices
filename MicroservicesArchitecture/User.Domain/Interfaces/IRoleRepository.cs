using Shared.Common.Interfaces;

namespace User.Domain.Interfaces
{
    public interface IRoleRepository : IRepository<Entities.Role>
    {
        Task<Entities.Role> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
