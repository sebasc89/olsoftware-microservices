using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using User.Application.Services;
using User.Domain.Interfaces;
using User.Infrastructure.Persistence;

namespace User.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<UserDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("UserDb"),
                    b => b.MigrationsAssembly(typeof(UserDbContext).Assembly.FullName)));

            services.AddScoped<IUserUnitOfWork, UserUnitOfWork>();

            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}