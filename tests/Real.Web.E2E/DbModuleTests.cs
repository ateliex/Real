using AwesomeAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Real.Infrastructure;

namespace Real;

[TestClass]
public class DbModuleTests
{
    [TestMethod]
    public void Deve_parar_na_abertura_quando_o_banco_e_de_uma_versao_anterior()
    {
        using var connection = OpenDatabase("RealOutdated");

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE "__EFMigrationsHistory" ("MigrationId" TEXT NOT NULL PRIMARY KEY, "ProductVersion" TEXT NOT NULL);
            INSERT INTO "__EFMigrationsHistory" VALUES ('20200101000000_Initial', '10.0.1');
            """;

        command.ExecuteNonQuery();

        var open = () => EnsureDatabaseExists(connection.ConnectionString);

        open.Should().Throw<OutdatedDatabaseException>().WithMessage("*versão anterior*RealOutdated*");
    }

    [TestMethod]
    public void Deve_abrir_quando_o_banco_e_da_versao_atual()
    {
        using var connection = OpenDatabase("RealCurrent");

        EnsureDatabaseExists(connection.ConnectionString);

        var reopen = () => EnsureDatabaseExists(connection.ConnectionString);

        reopen.Should().NotThrow();
    }

    // O banco em memória existe enquanto houver uma conexão aberta.
    private static SqliteConnection OpenDatabase(string name)
    {
        var connection = new SqliteConnection($"Data Source={name};Mode=Memory;Cache=Shared");

        connection.Open();

        return connection;
    }

    private static void EnsureDatabaseExists(string connectionString)
    {
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSqliteDbServices(connectionString)
            .BuildServiceProvider();

        services.EnsureDatabaseExists();
    }
}
