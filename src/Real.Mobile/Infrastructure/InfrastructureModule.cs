using Microsoft.Extensions.Configuration;

namespace Real.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddSqliteDbServices(configuration);

        services.AddStatelessServices();

        return services;
    }
}
