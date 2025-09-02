using Shared.Common.Interfaces;

namespace User.Domain.Interfaces
{
    public interface IUserUnitOfWork : IUnitOfWork
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        IRefreshTokenRepository RefreshTokens { get; }
    }
}
