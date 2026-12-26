using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Real.Data;
using Real.Infrastructure;
using Reqnroll.BoDi;

namespace Real.Support;

/// <summary>
/// Monta a Real.Application.Stateless sem a Web. Cada cenário ganha um banco SQLite novo, só em memória,
/// e o dia de hoje é o do ScenarioClock.
/// </summary>
[Binding]
public class StatelessHook
{
    private readonly IObjectContainer _objectContainer;

    private readonly ScenarioClock _clock;

    private readonly string _connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";

    private readonly SqliteConnection _connection;

    private ServiceProvider? _servicesProvider;

    private IServiceScope? _arrangeScope;

    private IServiceScope? _actScope;

    public StatelessHook(IObjectContainer objectContainer, ScenarioClock clock)
    {
        _objectContainer = objectContainer;

        _clock = clock;

        _connection = new SqliteConnection(_connectionString);
    }

    [BeforeScenario(Order = 0)]
    public void SetUp()
    {
        OpenDatabase();
        BuildApplication();
        CreateTables();
        KeepOnlyIcons();
        RegisterForSteps();
    }

    [AfterScenario]
    public void TearDown()
    {
        _actScope?.Dispose();

        _arrangeScope?.Dispose();

        _servicesProvider?.Dispose();

        _connection.Dispose();
    }

    // O banco em memória existe enquanto houver uma conexão aberta.
    private void OpenDatabase()
    {
        _connection.Open();
    }

    private void BuildApplication()
    {
        var services = new ServiceCollection();

        services.AddSqliteDbServices(_connectionString);

        services.AddStatelessServices();

        services.AddSingleton(new DateTimeSnapshot(() => _clock.Today));

        _servicesProvider = services.BuildServiceProvider();

        _arrangeScope = _servicesProvider.CreateScope();

        _actScope = _servicesProvider.CreateScope();
    }

    // Parte do modelo, sem passar pelas migrations.
    private void CreateTables()
    {
        Db.Database.EnsureCreated();
    }

    // O modelo traz junto as categorias e a conta do Seed; cada cenário cria as suas.
    private void KeepOnlyIcons()
    {
        Db.Contas.ExecuteDelete();

        Db.Categorias.ExecuteDelete();
    }

    // Os passos gravam num DbContext e a aplicação lê em outro. Com um escopo só, o EF completaria as
    // consultas com os objetos da memória, e um Include esquecido passaria despercebido.
    private void RegisterForSteps()
    {
        // Para os passos Dado (usando _arrangeScope)

        _objectContainer.RegisterInstanceAs(Db);

        // Para os passos Quando (usando _actScope)

        RegisterFromApplication<ApuracaoInterface>();
        RegisterFromApplication<RegistroTransacaoInterface>();
        RegisterFromApplication<RegistroPrevisaoInterface>();
    }

    private void RegisterFromApplication<T>() where T : class
    {
        _objectContainer.RegisterInstanceAs(_actScope!.ServiceProvider.GetRequiredService<T>());
    }

    private RealDbContext Db => _arrangeScope!.ServiceProvider.GetRequiredService<RealDbContext>();
}
