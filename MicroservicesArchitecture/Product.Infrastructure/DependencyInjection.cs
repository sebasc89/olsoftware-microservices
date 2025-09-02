using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Product.Application.Services;
using Product.Domain.Interfaces;
using Product.Infrastructure.Persistence;

namespace Product.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProductInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ProductDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ProductDb"),
                    b => b.MigrationsAssembly(typeof(ProductDbContext).Assembly.FullName)));

            services.AddScoped<IProductUnitOfWork, ProductUnitOfWork>();

            services.AddScoped<IAuditService, AuditService>();

            return services;
        }
    }
}