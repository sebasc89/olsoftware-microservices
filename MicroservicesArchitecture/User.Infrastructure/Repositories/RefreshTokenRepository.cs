using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Persistence;
using User.Domain.Entities;
using User.Domain.Interfaces;
using User.Infrastructure.Persistence;

namespace User.Infrastructure.Repositories
{
    public class RefreshTokenRepository : BaseRepository<RefreshToken>, IRefreshTokenRepository
    {
        private readonly UserDbContext _context;

        public RefreshTokenRepository(UserDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<RefreshToken> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == token &&
                                          rt.RevokedAt == null &&
                                          rt.ExpiresAt > DateTime.UtcNow,
                                          cancellationToken);
        }

        public async Task RevokeAllUserTokensAsync(Guid userId, string revokedByIp, CancellationToken cancellationToken = default)
        {
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = revokedByIp;
            }

            _context.RefreshTokens.UpdateRange(tokens);
        }

        public async Task<int> RemoveOldRefreshTokensAsync(Guid userId, int ttlDays, CancellationToken cancellationToken = default)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-ttlDays);

            var oldTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId &&
                           (rt.RevokedAt != null && rt.RevokedAt < cutoffDate) ||
                           rt.ExpiresAt < cutoffDate)
                .ToListAsync(cancellationToken);

            _context.RefreshTokens.RemoveRange(oldTokens);

            return oldTokens.Count;
        }
    }
}