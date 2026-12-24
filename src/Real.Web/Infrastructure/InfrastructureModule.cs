using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Real.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);

        services.AddStatelessServices();

        return services;
    }

    /// <summary>
    /// Cria ou atualiza o banco do modo Local. No modo Server, isso faz parte da implantação.
    /// </summary>
    public static void EnsureLocalDatabaseExists(this WebApplication app)
    {
        if (app.Configuration.GetDatabaseMode() == DatabaseMode.Local)
        {
            app.Services.EnsureDatabaseExists();
        }
    }

    private static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.GetDatabaseMode() == DatabaseMode.Local)
        {
            services.AddSqliteDbServices(configuration);
        }
        else
        {
            services.AddSqlServerDbServices(configuration);
        }
    }

    // Sem a chave, vale o modo Server: o SQLite só entra quando alguém pede.
    private static DatabaseMode GetDatabaseMode(this IConfiguration configuration)
    {
        return configuration.GetValue("Database", DatabaseMode.Server);
    }
}
