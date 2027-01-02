using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class TransacoesStepDefinitions
{
    private readonly TransacoesFixture _transacoesFixture;

    public TransacoesStepDefinitions(TransacoesFixture transacoesFixture)
    {
        _transacoesFixture = transacoesFixture;
    }

    [Given("que existem as seguintes transações:")]
    public void GivenQueExistemAsSeguintesTransacoes(DataTable table)
    {
        _transacoesFixture.AdicionaTransacoes(table.CreateItemsOf<TransacaoData>());
    }

    // Sem dizer o dia, vale o primeiro do mês da competência, como no Seed.
    [Given("que existe a transação {string} com as seguintes finanças:")]
    public void GivenQueExisteATransacaoComAsSeguintesFinancas(string transacao, DataTable table)
    {
        var financas = table.CreateItemsOf<FinancaData>().ToList();

        _transacoesFixture.AdicionaTransacao(transacao, financas.First().Competencia, financas);
    }

    [Given("que existe a transação {string}, de {DateTime}, com as seguintes finanças:")]
    public void GivenQueExisteATransacaoDoDiaComAsSeguintesFinancas(string transacao, DateTime data, DataTable table)
    {
        _transacoesFixture.AdicionaTransacao(transacao, DateOnly.FromDateTime(data), table.CreateItemsOf<FinancaData>());
    }

    [Given("que a transação {string} tem os seguintes lançamentos:")]
    public void GivenQueATransacaoTemOsSeguintesLancamentos(string transacao, DataTable table)
    {
        _transacoesFixture.AdicionaLancamentos(transacao, table.CreateItemsOf<LancamentoData>());
    }

    [Given("que existe a transação {string} sem finanças e com os seguintes lançamentos:")]
    public void GivenQueExisteATransacaoSemFinancas(string transacao, DataTable table)
    {
        var lancamentos = table.CreateItemsOf<LancamentoData>().ToList();

        _transacoesFixture.AdicionaTransacao(transacao, lancamentos.First().Data, financas: []);

        _transacoesFixture.AdicionaLancamentos(transacao, lancamentos);
    }

    [Given("que o lançamento da transação {string} tem o texto {string} no extrato")]
    public void GivenQueOLancamentoTemOTextoNoExtrato(string transacao, string texto)
    {
        _transacoesFixture.AdicionaExtrato(transacao, texto);
    }
}
