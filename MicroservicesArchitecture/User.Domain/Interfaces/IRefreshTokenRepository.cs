using Shared.Common.Interfaces;

namespace User.Domain.Interfaces
{
    public interface IRefreshTokenRepository : IRepository<Entities.RefreshToken>
    {
        Task<Entities.RefreshToken> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default);
        Task RevokeAllUserTokensAsync(Guid userId, string revokedByIp, CancellationToken cancellationToken = default);
        Task<int> RemoveOldRefreshTokensAsync(Guid userId, int ttlDays, CancellationToken cancellationToken = default);
    }
}
