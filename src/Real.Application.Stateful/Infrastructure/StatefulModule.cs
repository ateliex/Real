using Microsoft.Extensions.DependencyInjection;

namespace Real.Infrastructure;

public static class StatefulModule
{
    public static IServiceCollection AddStatefulServices(this IServiceCollection services)
    {
        services.AddDomainServices();

        return services;
    }
}
