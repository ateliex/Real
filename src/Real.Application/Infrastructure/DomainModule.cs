using Microsoft.Extensions.DependencyInjection;
using Real.Models;

namespace Real.Infrastructure;

[Author("Claude Opus 5.6")]
public static class DomainModule
{
    /// <summary>
    /// Registra os serviços do domínio, comuns às orquestrações Stateless e Stateful.
    /// </summary>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<ApuracaoService>();
        services.AddScoped<FinancasInteligentesProcuder>();
        services.AddSingleton(new DateTimeSnapshot(() => DateTime.Now));

        return services;
    }
}
