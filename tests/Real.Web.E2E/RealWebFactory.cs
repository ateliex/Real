using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Real.Data;
using Real.Infrastructure;

namespace Real;

/// <summary>
/// Sobe a aplicação Web num endereço de verdade, em modo local, com um banco SQLite só em memória.
/// O banco do usuário (Real.db ou SQL Server) nunca é aberto.
/// </summary>
public class RealWebFactory : WebApplicationFactory<Program>
{
    private const string ConnectionString = "Data Source=RealWebE2E;Mode=Memory;Cache=Shared";

    // O banco em memória existe enquanto houver uma conexão aberta.
    private readonly SqliteConnection _connection = new(ConnectionString);

    public RealWebFactory()
    {
        _connection.Open();

        UseKestrel(0);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.UseSetting("UseLocalDatabase", "true");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<RealDbContext>>();

            services.AddDbContext<RealDbContext>(options => options
                .UseSqlite(ConnectionString)
                .UseSqliteModel());
        });
    }

    public Uri Start()
    {
        StartServer();

        using var scope = Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<RealDbContext>();

        db.Database.EnsureCreated();

        TestData.Adiciona(db);

        return ClientOptions.BaseAddress;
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
