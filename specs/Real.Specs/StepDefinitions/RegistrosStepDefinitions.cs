using Real.Drivers;
using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class RegistrosStepDefinitions
{
    private readonly RegistrosStatelessDriver _registrosDriver;

    private readonly TransacoesFixture _transacoesFixture;

    private readonly PrevisoesFixture _previsoesFixture;

    private string _transacao = null!;

    private string? _recusa;

    public RegistrosStepDefinitions(
        RegistrosStatelessDriver registrosDriver,
        TransacoesFixture transacoesFixture,
        PrevisoesFixture previsoesFixture)
    {
        _registrosDriver = registrosDriver;

        _transacoesFixture = transacoesFixture;

        _previsoesFixture = previsoesFixture;
    }

    [Given("que vou registrar a transação {string} com as seguintes finanças:")]
    public void GivenQueVouRegistrarATransacao(string transacao, DataTable table)
    {
        var financas = table.CreateItemsOf<FinancaData>().ToList();

        _transacoesFixture.PreparaTransacao(transacao, financas.First().Competencia, financas);
    }

    [When("eu registrar a transação {string}")]
    public async Task WhenEuRegistrarATransacao(string transacao)
    {
        _transacao = transacao;

        _recusa = await _registrosDriver.RegistraTransacao(_transacoesFixture.ObtemTransacao(transacao));
    }

    [When("eu registrar a transação {string} sem finanças e com os seguintes lançamentos:")]
    public async Task WhenEuRegistrarATransacaoSemFinancas(string transacao, DataTable table)
    {
        var lancamentos = table.CreateItemsOf<LancamentoData>().ToList();

        _transacoesFixture.PreparaTransacao(transacao, lancamentos.First().Data, financas: []);

        _transacoesFixture.AdicionaLancamentos(transacao, lancamentos);

        await WhenEuRegistrarATransacao(transacao);
    }

    [When("eu registrar uma previsão de {decimal} para {string} em {competencia}")]
    public async Task WhenEuRegistrarUmaPrevisao(decimal valor, string categoria, DateOnly mes)
    {
        var previsao = _previsoesFixture.CriaPrevisao(new PrevisaoData { Categoria = categoria, Mes = mes, Valor = valor });

        _recusa = await _registrosDriver.RegistraPrevisao(previsao);
    }

    [Then("a transação deverá ser aceita")]
    public void ThenATransacaoDeveraSerAceita()
    {
        _recusa.Should().BeNull();

        _transacoesFixture.EstaGravada(_transacao).Should().BeTrue();
    }

    [Then("a transação deverá ser recusada, porque {motivo}")]
    public void ThenATransacaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);

        _transacoesFixture.EstaGravada(_transacao).Should().BeFalse();
    }

    [Then("a previsão deverá ser recusada, porque {motivo}")]
    public void ThenAPrevisaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);
    }
}
