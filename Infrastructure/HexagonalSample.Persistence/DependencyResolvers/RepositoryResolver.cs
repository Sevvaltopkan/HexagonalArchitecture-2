using HexagonalSample.Domain.SecondaryPorts;
using HexagonalSample.Persistence.EFData;
using HexagonalSample.Persistence.EFRepositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HexagonalSample.Persistence.DependencyResolvers
{
    public static class RepositoryResolver
    {
        public static void AddRepositoryService(this IServiceCollection services)
        {
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
        }
    }

    public static class DbContextResolver
    {
        public static void AddDbContextService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<MyContext>(opt => 
                opt.UseSqlServer(configuration.GetConnectionString("MyConnection")));
        }
    }
}
