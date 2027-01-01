using Real.Drivers;
using Real.Fixtures;
using Real.Mappers;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class RegistrosStepDefinitions
{
    private readonly RegistrosStatelessDriver _registrosDriver;

    private readonly RegistrosFixture _registrosFixture;

    private readonly TransacoesFixture _transacoesFixture;

    private TransacaoInputModel _transacao = null!;

    private Guid _transacaoId;

    private string? _recusa;

    public RegistrosStepDefinitions(
        RegistrosStatelessDriver registrosDriver,
        RegistrosFixture registrosFixture,
        TransacoesFixture transacoesFixture)
    {
        _registrosDriver = registrosDriver;

        _registrosFixture = registrosFixture;

        _transacoesFixture = transacoesFixture;
    }

    [Given("que preenchi a transação {string} com as seguintes finanças:")]
    public void GivenQuePreenchiATransacaoComAsSeguintesFinancas(string transacao, DataTable table)
    {
        var financas = table.CreateItemsOf<FinancaData>().ToList();

        _transacao = _registrosFixture.PreencheTransacao(transacao, financas.First().Competencia, financas);
    }

    [Given("que preenchi a transação {string} com os seguintes lançamentos:")]
    public void GivenQuePreenchiATransacaoComOsSeguintesLancamentos(string transacao, DataTable table)
    {
        _transacao.Descricao.Should().Be(transacao, "é a transação que o cenário montou");

        _transacao.Lancamentos = _registrosFixture.PreencheLancamentos(table.CreateItemsOf<LancamentoData>());
    }

    [When("eu registrar a seguinte transação:")]
    public async Task WhenEuRegistrarASeguinteTransacao(DataTable table)
    {
        _transacao = _registrosFixture.PreencheTransacao(table.CreateItemsOf<TransacaoData>().Single());

        await RegistraTransacao();
    }

    [When("eu registrar a transação {string}")]
    public async Task WhenEuRegistrarATransacao(string transacao)
    {
        _transacao.Descricao.Should().Be(transacao, "é a transação que o cenário montou");

        await RegistraTransacao();
    }

    [When("eu registrar a transação {string} sem finanças e com os seguintes lançamentos:")]
    public async Task WhenEuRegistrarATransacaoSemFinancas(string transacao, DataTable table)
    {
        var lancamentos = table.CreateItemsOf<LancamentoData>().ToList();

        _transacao = _registrosFixture.PreencheTransacao(transacao, lancamentos.First().Data, financas: []);

        _transacao.Lancamentos = _registrosFixture.PreencheLancamentos(lancamentos);

        await RegistraTransacao();
    }

    // O dia não importa: não há nada nele.
    [When("eu registrar a transação {string} sem finanças nem lançamentos")]
    public async Task WhenEuRegistrarATransacaoVazia(string transacao)
    {
        _transacao = _registrosFixture.PreencheTransacao(transacao, data: default, financas: []);

        await RegistraTransacao();
    }

    [When("eu excluir a transação {string}")]
    public async Task WhenEuExcluirATransacao(string transacao)
    {
        _transacaoId = _transacoesFixture.ObtemTransacao(transacao).Id;

        await _registrosDriver.ExcluiTransacao(_transacaoId);
    }

    [When("eu registrar uma previsão de {decimal} para {string} em {competencia}")]
    public async Task WhenEuRegistrarUmaPrevisao(decimal valor, string categoria, DateOnly mes)
    {
        var previsao = _registrosFixture.PreenchePrevisao(categoria, mes, valor);

        _recusa = await _registrosDriver.RegistraPrevisao(previsao);
    }

    [Then("a transação registrada deverá ser:")]
    public async Task ThenATransacaoRegistradaDeveraSer(DataTable table)
    {
        var esperada = table.CreateItemsOf<TransacaoRegistradaData>().Single();

        (await ConsultaTransacaoRegistrada()).Should().BeEquivalentTo(SeparaFinancaDoLancamento(esperada));
    }

    // Aceita é ficar gravada como foi digitada.
    [Then("a transação deverá ser aceita")]
    public async Task ThenATransacaoDeveraSerAceita()
    {
        (await ConsultaTransacaoRegistrada()).Should().BeEquivalentTo(_transacao);
    }

    [Then("a transação deverá ser recusada, porque {motivo}")]
    public void ThenATransacaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);

        _transacoesFixture.EstaGravada(_transacao.Descricao).Should().BeFalse();
    }

    [Then("não deverá restar nada da transação {string}")]
    public void ThenNaoDeveraRestarNadaDaTransacao(string transacao)
    {
        _transacoesFixture.RestaAlgo(_transacaoId).Should().BeFalse("a transação '{0}' foi excluída inteira", transacao);
    }

    [Then("a transação {string} deverá continuar como estava")]
    public async Task ThenATransacaoDeveraContinuarComoEstava(string transacao)
    {
        var comoEstava = _transacoesFixture.ObtemTransacao(transacao).ToModel();

        (await _registrosDriver.ConsultaTransacao(comoEstava.Id)).Should().BeEquivalentTo(comoEstava);
    }

    [Then("a previsão deverá ser recusada, porque {motivo}")]
    public void ThenAPrevisaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);
    }

    private async Task RegistraTransacao()
    {
        (_transacaoId, _recusa) = await _registrosDriver.RegistraTransacao(_transacao);
    }

    private Task<TransacaoDataModel> ConsultaTransacaoRegistrada()
    {
        _recusa.Should().BeNull();

        return _registrosDriver.ConsultaTransacao(_transacaoId);
    }

    // A tabela traz a finança e o lançamento na mesma linha; a aplicação os devolve separados.
    private static object SeparaFinancaDoLancamento(TransacaoRegistradaData transacao)
    {
        var financa = new
        {
            transacao.Descricao,
            Categoria = new { Nome = transacao.Categoria },
            TipoFinancaId = transacao.Tipo,
            transacao.Competencia,
            transacao.Valor
        };

        var lancamento = new { Conta = new { Nome = transacao.Conta }, transacao.Data, transacao.Valor };

        return new
        {
            transacao.Descricao,
            transacao.Data,
            Financas = new[] { financa },
            Lancamentos = new[] { lancamento }
        };
    }
}
