using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Real.Data;
using Real.Data.Services;
using Real.Repositories;

namespace Real.Infrastructure;

public static class SqlServerDbModule
{
    public static IServiceCollection AddSqlServerDbServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        //

        services.AddDbContext<RealDbContext>(options =>
            options
                .UseSqlServer(connectionString, b => b.MigrationsAssembly("Real.EntityFrameworkCore.SqlServer"))
                .UseSqlServerModel()
                .UseSeedData(configuration.GetSeedMode()));

        services.AddScoped<TransacoesRepositoryInterface, TransacoesDbService>();
        services.AddScoped<PrevisoesRepositoryInterface, PrevisoesDbService>();
        services.AddScoped<ContasRepositoryInterface, ContasSqlServerService>();
        services.AddScoped<ApuracoesRepositoryInterface, ApuracoesSqlServerService>();
        services.AddScoped<CategoriasRepositoryInterface, CategoriasSqlServerService>();

        return services;
    }

    public static DbContextOptionsBuilder UseSqlServerModel(this DbContextOptionsBuilder optionsBuilder)
    {
        return optionsBuilder.ReplaceService<IModelCustomizer, SqlServerModelCustomizer>();
    }
}
