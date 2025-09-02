using User.Domain.Entities;

namespace User.Application.Services
{
    public interface ITokenService
    {
        (string token, DateTime expiresAt) GenerateAccessToken(Domain.Entities.User user, List<string> roles);
        Task<RefreshToken> GenerateRefreshToken(Guid userId, string ipAddress, CancellationToken cancellationToken = default);
        Task<(Guid userId, List<string> roles)> ValidateAccessToken(string token);
        Task RevokeRefreshToken(string token, string ipAddress, CancellationToken cancellationToken = default);
    }
}