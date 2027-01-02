using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Real.Data;
using Real.Infrastructure;
using Real.Models;

namespace Real;

/// <summary>
/// Toda entidade ganha uma Version nova ao ser gravada. A da transação é dela inteira: mudar só uma finança ou só um
/// lançamento também conta.
/// </summary>
[TestClass]
public class RealDbContextTests
{
    private readonly SqliteConnection _connection = new($"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared");

    private ServiceProvider _services = null!;

    private Guid _transacaoId;

    private byte[]? _versaoRegistrada;

    [TestMethod]
    public void Deve_dar_uma_versao_a_transacao_registrada()
    {
        _versaoRegistrada.Should().NotBeNull();
    }

    [TestMethod]
    public void Deve_mudar_a_versao_quando_so_a_transacao_muda()
    {
        Muda(x => x.Descricao = "Outra descrição fictícia");

        LeVersao().Should().NotBeNull().And.NotEqual(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_mudar_a_versao_quando_so_uma_financa_muda()
    {
        Muda(x => x.Financas.First().Descricao = "Outra finança fictícia");

        LeVersao().Should().NotBeNull().And.NotEqual(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_mudar_a_versao_quando_so_um_lancamento_muda()
    {
        Muda(x => x.Lancamentos.First().Descricao = "Outro lançamento fictício");

        LeVersao().Should().NotBeNull().And.NotEqual(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_mudar_a_versao_quando_entra_um_lancamento()
    {
        Muda(x => x.Lancamentos.Add(CriaLancamento(x.Lancamentos.First().ContaId, 0)));

        LeVersao().Should().NotBeNull().And.NotEqual(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_mudar_a_versao_quando_sai_uma_financa()
    {
        Muda(x => x.Financas.Remove(x.Financas.First()));

        LeVersao().Should().NotBeNull().And.NotEqual(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_manter_a_versao_quando_nada_muda()
    {
        Muda(x => { });

        LeVersao().Should().NotBeNull().And.Equal(_versaoRegistrada);
    }

    [TestMethod]
    public void Deve_recusar_a_gravacao_de_quem_leu_a_versao_anterior()
    {
        using var janela = _services.CreateScope();

        var db = janela.ServiceProvider.GetRequiredService<RealDbContext>();

        ObtemTransacao(db).Financas.First().Valor = -60;

        Muda(x => x.Lancamentos.First().Valor = -70);

        var grava = () => db.SaveChanges();

        grava.Should().Throw<DbUpdateConcurrencyException>();
    }

    [TestMethod]
    public void Deve_mudar_a_versao_de_uma_conta_quando_ela_muda()
    {
        var anterior = MudaConta("Conta fictícia");

        anterior.Should().NotBeNull();

        MudaConta("Outra conta fictícia").Should().NotBeNull().And.NotEqual(anterior);
    }

    [TestMethod]
    public void Deve_recusar_a_gravacao_de_uma_conta_por_quem_leu_a_versao_anterior()
    {
        using var janela = _services.CreateScope();

        var db = janela.ServiceProvider.GetRequiredService<RealDbContext>();

        db.Contas.First().Nome = "Conta fictícia";

        MudaConta("Outra conta fictícia");

        var grava = () => db.SaveChanges();

        grava.Should().Throw<DbUpdateConcurrencyException>();
    }

    private void Muda(Action<Transacao> muda)
    {
        UseDatabase(db =>
        {
            muda(ObtemTransacao(db));

            return db.SaveChanges();
        });
    }

    private byte[]? LeVersao()
    {
        return UseDatabase(db => ObtemTransacao(db).Version);
    }

    private byte[]? MudaConta(string nome)
    {
        return UseDatabase(db =>
        {
            var conta = db.Contas.First();

            conta.Nome = nome;

            db.SaveChanges();

            return conta.Version;
        });
    }

    // Cada uso é um contexto novo, como em cada janela.
    private T UseDatabase<T>(Func<RealDbContext, T> use)
    {
        using var scope = _services.CreateScope();

        return use(scope.ServiceProvider.GetRequiredService<RealDbContext>());
    }

    private Transacao ObtemTransacao(RealDbContext db)
    {
        return db.Transacoes.Include(x => x.Financas).Include(x => x.Lancamentos).Single(x => x.Id == _transacaoId);
    }

    private static Guid AdicionaTransacao(RealDbContext db)
    {
        var categoriaId = db.Categorias.First().Id!;

        var contaId = db.Contas.First().Id;

        var transacao = new Transacao
        {
            Descricao = "Transação fictícia",
            Data = new DateOnly(2030, 1, 10),
            Financas = [CriaFinanca(categoriaId, -50), CriaFinanca(categoriaId, -50)],
            Lancamentos = [CriaLancamento(contaId, -50), CriaLancamento(contaId, -50)]
        };

        db.Add(transacao);

        db.SaveChanges();

        return transacao.Id;
    }

    private static Financa CriaFinanca(string categoriaId, decimal valor)
    {
        return new Financa
        {
            Descricao = "Finança fictícia",
            Competencia = new DateOnly(2030, 1, 1),
            Valor = valor,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            CategoriaId = categoriaId
        };
    }

    private static Lancamento CriaLancamento(Guid contaId, decimal valor)
    {
        return new Lancamento { Data = new DateOnly(2030, 1, 10), Valor = valor, ContaId = contaId };
    }

    [TestInitialize]
    public void RegistraTransacao()
    {
        // O banco em memória existe enquanto houver uma conexão aberta.
        _connection.Open();

        _services = new ServiceCollection()
            .AddLogging()
            .AddSqliteDbServices(_connection.ConnectionString)
            .BuildServiceProvider();

        _services.EnsureDatabaseExists();

        _transacaoId = UseDatabase(AdicionaTransacao);

        _versaoRegistrada = LeVersao();
    }

    [TestCleanup]
    public void CloseDatabase()
    {
        _services.Dispose();

        _connection.Dispose();
    }
}
