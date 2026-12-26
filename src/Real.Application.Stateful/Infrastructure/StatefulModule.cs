using Microsoft.Extensions.DependencyInjection;

namespace Real.Infrastructure;

[Author("Claude Opus 5.6")]
public static class StatefulModule
{
    public static IServiceCollection AddStatefulServices(this IServiceCollection services)
    {
        services.AddDomainServices();

        return services;
    }
}
