using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Real.Data;
using Real.Infrastructure;
using Reqnroll.BoDi;

namespace Real.Support;

/// <summary>
/// Monta a Real.Application.Stateless sem a Web. Cada cenário ganha um banco SQLite novo, só em memória.
/// </summary>
[Binding]
public class StatelessHook
{
    private readonly IObjectContainer _objectContainer;

    private readonly string _connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";

    private readonly SqliteConnection _connection;

    private ServiceProvider? _services;

    private IServiceScope? _scope;

    public StatelessHook(IObjectContainer objectContainer)
    {
        _objectContainer = objectContainer;

        _connection = new SqliteConnection(_connectionString);
    }

    [BeforeScenario(Order = 0)]
    public void Monta()
    {
        AbreBanco();
        MontaAplicacao();
        CriaTabelas();
        EntregaAosPassos();
    }

    // O banco em memória existe enquanto houver uma conexão aberta.
    private void AbreBanco()
    {
        _connection.Open();
    }

    private void MontaAplicacao()
    {
        var services = new ServiceCollection();

        services.AddSqliteDbServices(_connectionString);

        services.AddStatelessServices();

        _services = services.BuildServiceProvider();

        _scope = _services.CreateScope();
    }

    private void CriaTabelas()
    {
        Obtem<RealDbContext>().Database.Migrate();
    }

    private void EntregaAosPassos()
    {
        _objectContainer.RegisterInstanceAs(Obtem<RealDbContext>());

        _objectContainer.RegisterInstanceAs(Obtem<ApuracaoInterface>());
    }

    private T Obtem<T>() where T : notnull
    {
        return _scope!.ServiceProvider.GetRequiredService<T>();
    }

    [AfterScenario]
    public void Desmonta()
    {
        _scope?.Dispose();

        _services?.Dispose();

        _connection.Dispose();
    }
}
