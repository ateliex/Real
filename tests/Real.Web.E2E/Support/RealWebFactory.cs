using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Real.Data;
using Real.Infrastructure;

namespace Real.Support;

/// <summary>
/// Sobe a aplicação Web num endereço de verdade, no modo Local, com um banco SQLite só em memória, criado por ela mesma.
/// O banco do usuário (Real.db ou SQL Server) nunca é aberto.
/// </summary>
public class RealWebFactory : WebApplicationFactory<Program>
{
    // Cada classe de testes tem o seu banco.
    private readonly string _connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";

    private readonly SqliteConnection _connection;

    public RealWebFactory()
    {
        // O banco em memória existe enquanto houver uma conexão aberta.
        _connection = new SqliteConnection(_connectionString);

        _connection.Open();

        UseKestrel(0);
    }

    public Uri Start()
    {
        StartServer();

        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<RealDbContext>();

        TestData.Adiciona(db);

        return ClientOptions.BaseAddress;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.UseSetting("Database", "Local");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<RealDbContext>>();

            services.AddSqliteDbServices(_connectionString);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
