using Shared.Common.Interfaces;

namespace User.Domain.Interfaces
{
    public interface IUserRepository : IRepository<Entities.User>
    {
        Task<Entities.User> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<Entities.User> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<Entities.User> GetWithRolesAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> IsEmailUniqueAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
        Task<bool> IsUsernameUniqueAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default);
        Task<List<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
