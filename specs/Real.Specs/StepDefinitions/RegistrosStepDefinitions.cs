using AwesomeAssertions.Equivalency;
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

    private bool _excluidaNesseMeioTempo;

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

    [Given("que preenchi a correção da transação {string} com as seguintes finanças:")]
    public void GivenQuePreenchiACorrecaoComAsSeguintesFinancas(string transacao, DataTable table)
    {
        var existente = _transacoesFixture.ObtemTransacao(transacao);

        _transacao = _registrosFixture.PreencheCorrecao(existente, table.CreateItemsOf<FinancaData>());
    }

    [Given("que preenchi a correção da transação {string} com os seguintes lançamentos:")]
    public void GivenQuePreenchiACorrecaoComOsSeguintesLancamentos(string transacao, DataTable table)
    {
        var existente = _transacoesFixture.ObtemTransacao(transacao);

        _transacao.Lancamentos = _registrosFixture.PreencheLancamentosDaCorrecao(existente, table.CreateItemsOf<LancamentoData>());
    }

    [Given("que consultei a transação {string}")]
    public void GivenQueConsulteiATransacao(string transacao)
    {
        var existente = _transacoesFixture.ObtemTransacao(transacao);

        _transacaoId = existente.Id;

        _transacao = _registrosFixture.PreencheCorrecao(existente);
    }

    [Given("que, nesse meio-tempo, ela foi corrigida")]
    public void GivenQueNesseMeioTempoElaFoiCorrigida()
    {
        _transacoesFixture.CorrigeNesseMeioTempo(_transacaoId);
    }

    [Given("que, nesse meio-tempo, ela foi excluída")]
    public void GivenQueNesseMeioTempoElaFoiExcluida()
    {
        _transacoesFixture.ExcluiNesseMeioTempo(_transacaoId);

        _excluidaNesseMeioTempo = true;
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

    [When("eu corrigir a transação {string} para:")]
    public async Task WhenEuCorrigirATransacaoPara(string transacao, DataTable table)
    {
        var existente = _transacoesFixture.ObtemTransacao(transacao);

        _transacao = _registrosFixture.PreencheCorrecao(existente, table.CreateItemsOf<TransacaoData>().Single());

        await CorrigeTransacao(transacao);
    }

    [When("eu corrigir a transação {string}")]
    public async Task WhenEuCorrigirATransacao(string transacao)
    {
        await CorrigeTransacao(transacao);
    }

    [When("eu corrigir só as finanças da transação {string} para:")]
    public async Task WhenEuCorrigirSoAsFinancasDaTransacaoPara(string transacao, DataTable table)
    {
        var existente = _transacoesFixture.ObtemTransacao(transacao);

        _transacao = _registrosFixture.PreencheCorrecao(existente, table.CreateItemsOf<FinancaData>());

        await CorrigeTransacao(transacao);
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
    [Then("a transação corrigida deverá ser:")]
    public async Task ThenATransacaoRegistradaDeveraSer(DataTable table)
    {
        var esperada = table.CreateItemsOf<TransacaoRegistradaData>().Single();

        (await ConsultaTransacaoRegistrada()).Should().BeEquivalentTo(SeparaFinancaDoLancamento(esperada));
    }

    // Aceita é ficar gravada como foi preenchida.
    [Then("a transação deverá ser aceita")]
    [Then("a correção deverá ser aceita")]
    public async Task ThenATransacaoDeveraSerAceita()
    {
        (await ConsultaTransacaoRegistrada()).Should().BeEquivalentTo(_transacao, ConfereSoOsIdsPreenchidos);
    }

    [Then("a transação deverá ser recusada, porque {motivo}")]
    public void ThenATransacaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);

        _transacoesFixture.EstaGravada(_transacao.Descricao).Should().BeFalse();
    }

    [Then("a correção deverá ser recusada, porque {motivo}")]
    public async Task ThenACorrecaoDeveraSerRecusada(string motivo)
    {
        _recusa.Should().Be(motivo);

        if (_excluidaNesseMeioTempo)
        {
            ThenNaoDeveraRestarNadaDaTransacao(_transacao.Descricao);
        }
        else
        {
            await ThenATransacaoDeveraContinuarComoEstava(_transacao.Descricao);
        }
    }

    [Then("o lançamento deverá continuar com o texto {string} no extrato")]
    public void ThenOLancamentoDeveraContinuarComOTextoNoExtrato(string texto)
    {
        _transacoesFixture.ObtemExtrato(_transacaoId).Should().Be(texto);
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

    private async Task CorrigeTransacao(string transacao)
    {
        _transacaoId = _transacoesFixture.ObtemTransacao(transacao).Id;

        _recusa = await _registrosDriver.CorrigeTransacao(_transacaoId, _transacao);
    }

    private Task<TransacaoDataModel> ConsultaTransacaoRegistrada()
    {
        _recusa.Should().BeNull();

        return _registrosDriver.ConsultaTransacao(_transacaoId);
    }

    // A finança e o lançamento novos só ganham o Id ao serem gravados; os que já existiam continuam com o deles. A Version
    // muda a cada gravação.
    private static EquivalencyOptions<TransacaoInputModel> ConfereSoOsIdsPreenchidos(EquivalencyOptions<TransacaoInputModel> options)
    {
        return options
            .Excluding(x => x.Version)
            .Using<Guid?>(x => x.Subject.Should().Be(x.Expectation ?? x.Subject))
            .WhenTypeIs<Guid?>();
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
