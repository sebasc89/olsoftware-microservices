using Shared.Infrastructure.Persistence;
using User.Domain.Interfaces;
using User.Infrastructure.Repositories;

namespace User.Infrastructure.Persistence
{
    public class UserUnitOfWork : BaseUnitOfWork, IUserUnitOfWork
    {
        private readonly UserDbContext _context;
        private IUserRepository _users;
        private IRoleRepository _roles;
        private IRefreshTokenRepository _refreshTokens;

        public UserUnitOfWork(UserDbContext context) : base(context)
        {
            _context = context;
        }

        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
    }
}