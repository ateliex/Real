using Microsoft.Extensions.DependencyInjection;
using Real.Models;
using Real.Services;

namespace Real.Infrastructure;

[Author("Claude Opus 5.6")]
public static class StatelessModule
{
    public static IServiceCollection AddStatelessServices(this IServiceCollection services)
    {
        services.AddDomainServices();

        services.AddScoped<ApuracaoInterface, ApuracoesAppService>();
        services.AddScoped<ConsultaApuracoesInterface, ApuracoesAppService>();
        services.AddScoped<ExclusaoApuracaoInterface, ApuracoesAppService>();

        services.AddScoped<RegistroTransacaoInterface, RegistrosAppService>();
        services.AddScoped<ConsultaTransacaoInterface, RegistrosAppService>();
        services.AddScoped<CorrecaoTransacaoInterface, RegistrosAppService>();
        services.AddScoped<ExclusaoTransacaoInterface, RegistrosAppService>();
        services.AddScoped<RegistroPrevisaoInterface, RegistrosAppService>();

        services.AddScoped<ConsultaContasInterface, ContasAppService>();

        services.AddScoped<ConsultaCategoriasInterface, CategoriaAppService>();
        services.AddScoped<CadastroCategoriaInterface, CategoriaAppService>();
        services.AddScoped<ExclusaoCategoriaInterface, CategoriaAppService>();

        return services;
    }
}
