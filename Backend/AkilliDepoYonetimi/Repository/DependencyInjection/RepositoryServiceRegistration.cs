using Entity.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository.Repositories;

namespace Repository.DependencyInjection;
public static class RepositoryServiceRegistration
{
    public static IServiceCollection AddRepository(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString =
            configuration.GetConnectionString("SqlServer")!;

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString, x=>x.MigrationsAssembly("Repository"));
        });

        services.AddScoped<IUnitOfWorkRepository, UnitOfWorkRepository>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IStockMovementRepository, StockMovementRepository>();

        return services;
    }
}