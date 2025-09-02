using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Persistence;
using User.Domain.Entities;
using User.Domain.Interfaces;
using User.Infrastructure.Persistence;

namespace User.Infrastructure.Repositories
{
    public class RoleRepository : BaseRepository<Role>, IRoleRepository
    {
        private readonly UserDbContext _context;

        public RoleRepository(UserDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Role> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
        }
    }
}