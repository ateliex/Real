using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Real.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var useLocalDatabase = configuration.GetValue<bool>("UseLocalDatabase");

        if (useLocalDatabase)
        {
            services.AddSqliteDbServices(configuration);
        }
        else
        {
            services.AddSqlServerDbServices(configuration);
        }

        services.AddStatelessServices();

        return services;
    }
}
