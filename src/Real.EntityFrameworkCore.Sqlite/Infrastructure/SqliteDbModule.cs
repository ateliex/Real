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
        var seedMode = configuration.GetSeedMode();

        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        // A demonstração tem um banco só dela, para não se misturar com os dados do usuário.
        var dataSource = Path.Combine(appDataPath, seedMode == SeedMode.Cenario1 ? "Real.Demo.db" : "Real.db");

        services.AddSqliteDbServices($"Data Source={dataSource}");

        services.ConfigureDbContext<RealDbContext>(options => options.UseSeedData(seedMode));

        return services;
    }

    /// <summary>
    /// Usa o banco indicado na conexão, sem o Seed. É a versão dos testes, que nunca abrem o Real.db.
    /// </summary>
    public static IServiceCollection AddSqliteDbServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<RealDbContext>(options =>
            options
                .UseSqlite(connectionString, b => b.MigrationsAssembly("Real.EntityFrameworkCore.Sqlite"))
                .UseSqliteModel());

        services.AddScoped<TransacoesRepositoryInterface, TransacoesDbService>();
        services.AddScoped<PrevisoesRepositoryInterface, PrevisoesDbService>();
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
