using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Real.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);

        services.AddStatefulServices();

        return services;
    }

    // O aplicativo usa SQLite. O SQL Server serve só para desenvolver, pelo perfil "SQL Server" do launchSettings.json.
    private static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.GetValue("Database", DatabaseMode.Local) == DatabaseMode.Server)
        {
            services.AddSqlServerDbServices(configuration);
        }
        else
        {
            services.AddSqliteDbServices(configuration);
        }
    }
}
