using System;
using Microsoft.VisualBasic;
using Real.Data;
using Real.Drivers;
using Real.Models;
using Real.Support;
using Reqnroll;

namespace Real.StepDefinitions;

[Binding]
public class ApuracaoMensalPorCategoriaStepDefinitions
{
    private readonly ApuracoesStatelessDriver _apuracoesDriver;
    private readonly RealDbContext _db;

    private ApuracaoMensalOutput _output;

    public ApuracaoMensalPorCategoriaStepDefinitions(
        ApuracoesStatelessDriver apuracoesDriver,
        RealDbContext db)
    {
        _apuracoesDriver = apuracoesDriver;
        _db = db;
    }

    [Given("que existe as seguintes finanças à vista:")]
    public void GivenQueExisteAsSeguintesFinancasAVista(DataTable dataTable)
    {
        var dataSet = dataTable.CreateSet(() => new FinancaData
        {

        });

        var financas =
            from data in dataSet
            join conta in _db.Contas on data.Conta equals conta.Nome into gj
            from subConta in gj.DefaultIfEmpty()
            select new Financa
            {
                Id = Guid.NewGuid(),
                ContaId = subConta?.Id ?? Guid.NewGuid(),
                Competencia = DateOnly.FromDateTime(data.Competencia),
                Data = data.Data,
                CategoriaId = data.Categoria,
                Descricao = data.Descricao,
                Valor = data.Valor,
                TipoFinancaId = data.Tipo
            };

        _db.Financas.AddRange(financas);
        _db.SaveChanges();
    }

    [Given("que existe as seguintes finanças a prazo:")]
    public void GivenQueExisteAsSeguintesFinancasAPrazo(DataTable dataTable)
    {
        var dataSet = dataTable.CreateSet(() => new FinancaData
        {

        });

        var financas =
            from data in dataSet
            join conta in _db.Contas on data.Conta equals conta.Nome into gj
            from subConta in gj.DefaultIfEmpty()
            select new Financa
            {
                Id = Guid.NewGuid(),
                ContaId = subConta?.Id ?? Guid.NewGuid(),
                Competencia = DateOnly.FromDateTime(data.Competencia),
                Data = data.Data,
                CategoriaId = data.Categoria,
                Descricao = data.Descricao,
                Valor = data.Valor,
                TipoFinancaId = data.Tipo
            };

        _db.Financas.AddRange(financas);
        _db.SaveChanges();
    }

    [Given("que uma finança a prazo foi criada como:")]
    public void GivenQueUmaFinancaAPrazoFoiCriadaComo(DataTable dataTable)
    {
        var dataSet = dataTable.CreateSet(() => new CriacaoFinancaAPrazoInput
        {
            Conta = "Conta",
            Competencia = StatelessHook.Hoje,
            Data = StatelessHook.Hoje,
            Categoria = "Categoria",
            Descricao = "Descrição",
            Valor = 0,
            Tipo = TipoFinancaEnum.Despesa
        });

        var financas =
            from data in dataSet
            join conta in _db.Contas on data.Conta equals conta.Nome into gj
            from subConta in gj.DefaultIfEmpty()
            select new Financa
            {
                Id = Guid.NewGuid(),
                ContaId = subConta?.Id ?? Guid.NewGuid(),
                Competencia = DateOnly.FromDateTime(data.Competencia),
                Data = data.Data,
                CategoriaId = data.Categoria,
                Descricao = data.Descricao,
                Valor = data.Valor,
                TipoFinancaId = data.Tipo
            };

        _db.Financas.AddRange(financas);
        _db.SaveChanges();
    }

    [When("eu criar uma finança a prazo como:")]
    public void WhenEuCriarUmaFinancaAPrazoComo(DataTable dataTable)
    {
        throw new PendingStepException();
    }

    [When("eu apurar as finanças por categoria do mês de {string} de {int} em regime de competência")]
    public async Task WhenEuApurarAsFinancasPorCategoriaDoMesEmRegimeDeCompetencia(string mes, int ano)
    {
        _output = await _apuracoesDriver.ApuraCategoriasDoMes(CompetenciaDe(mes, ano), RegimeApuracaoEnum.Competencia);
    }

    [Then("a apuração mensal de finanças por categoria deverá ser:")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraSer(DataTable dataTable)
    {

    }

    [Then("a apuração mensal de finanças por categoria deverá ter {float} de receitas")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerDeReceitas(decimal valor)
    {
        _output.ValorReceitas.Should().Be(valor);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter {float} de despesas")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerDeDespesas(decimal valor)
    {
        _output.ValorDespesas.Should().Be(valor);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter {float} de saldo")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerDeSaldo(decimal valor)
    {
        _output.ValorSaldo.Should().Be(valor);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter {float} de saldo acumulado")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerDeSaldoAcumulado(decimal valor)
    {
        _output.ValorSaldoAcumulado.Should().Be(valor);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter {float} de saldo total")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerDeSaldoTotal(decimal valor)
    {
        _output.ValorSaldoTotal.Should().Be(valor);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter as seguintes receitas:")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerAsSeguintesReceitas(DataTable dataTable)
    {
        var dataSet = dataTable.CreateSet(() => new ApuracaoCategoriaOutput
        {
            Nome = "Receita #1",
        });

        dataTable.CompareToSet(_output.Receitas);
    }

    [Then("a apuração mensal de finanças por categoria deverá ter as seguintes despesas:")]
    public void ThenAApuracaoMensalDeFinancasPorCategoriaDeveraTerAsSeguintesDespesas(DataTable dataTable)
    {
        var dataSet = dataTable.CreateSet(() => new ApuracaoCategoriaOutput
        {
            Nome = "Despesa #1",
        });

        dataTable.CompareToSet(_output.Despesas);
    }

    private static DateOnly CompetenciaDe(string mes, int ano)
    {
        return new DateOnly(ano, DateTime.ParseExact(mes, "MMMM", null).Month, 1);
    }
}
