using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Real.Data;
using Real.Data.Services;
using Real.Repositories;

namespace Real.Infrastructure;

public static class SqliteDbModule
{
    public static IServiceCollection AddSqliteDbServices(this IServiceCollection services, IConfiguration configuration)
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        var dataSource = Path.Combine(appDataPath, "Real.db");

        services.AddDbContext<RealDbContext>(options =>
            options
                .UseSqlite($"Data Source={dataSource}", b => b.MigrationsAssembly("Real.EntityFrameworkCore.Sqlite"))
                .UseSqliteModel()
                .UseSeedData());

        services.AddScoped<ContasRepositoryInterface, ContasSqliteService>();
        services.AddScoped<ApuracoesRepositoryInterface, ApuracoesSqliteService>();
        services.AddScoped<CategoriasRepositoryInterface, CategoriasSqliteService>();

        return services;
    }

    public static DbContextOptionsBuilder UseSqliteModel(this DbContextOptionsBuilder optionsBuilder)
    {
        return optionsBuilder.ReplaceService<IModelCustomizer, SqliteModelCustomizer>();
    }
}
