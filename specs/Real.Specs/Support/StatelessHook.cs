using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Real.Data;
using Real.Data.Services;
using Real.Infrastructure;
using Real.Repositories;
using Real.Services;
using Reqnroll.BoDi;

namespace Real.Support;

/// <summary>
/// Monta a Real.Application.Stateless sem a Web. Cada cenário ganha um banco SQLite novo, só em memória.
/// </summary>
[Binding]
public class StatelessHook
{
    private readonly IObjectContainer _objectContainer;

    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    private ServiceProvider? _services;

    private IServiceScope? _scope;

    public StatelessHook(IObjectContainer objectContainer)
    {
        _objectContainer = objectContainer;
    }

    [BeforeScenario(Order = 0)]
    public void Monta()
    {
        // O banco em memória existe enquanto a conexão estiver aberta.
        _connection.Open();

        var services = new ServiceCollection();

        services.AddDbContext<RealDbContext>(options => options
            .UseSqlite(_connection, b => b.MigrationsAssembly("Real.EntityFrameworkCore.Sqlite"))
            .UseSqliteModel());

        services.AddScoped<ContasRepositoryInterface, ContasSqliteService>();
        services.AddScoped<ApuracoesRepositoryInterface, ApuracoesSqliteService>();
        services.AddScoped<CategoriasRepositoryInterface, CategoriasSqliteService>();

        services.AddScoped<FinancasInteligentesProcuder>();
        services.AddScoped<ApuracaoService>();
        services.AddScoped<ApuracaoInterface, ApuracoesAppService>();

        _services = services.BuildServiceProvider();

        _scope = _services.CreateScope();

        var db = _scope.ServiceProvider.GetRequiredService<RealDbContext>();

        db.Database.Migrate();

        _objectContainer.RegisterInstanceAs(db);

        _objectContainer.RegisterInstanceAs(_scope.ServiceProvider.GetRequiredService<ApuracaoInterface>());
    }

    [AfterScenario]
    public void Desmonta()
    {
        _scope?.Dispose();

        _services?.Dispose();

        _connection.Dispose();
    }
}
