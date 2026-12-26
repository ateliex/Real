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

    [Given("que existe a transação {string} com as seguintes finanças:")]
    public void GivenQueExisteATransacaoComAsSeguintesFinancas(string transacao, DataTable table)
    {
        _transacoesFixture.AdicionaTransacao(transacao, table.CreateItemsOf<FinancaData>());
    }

    [Given("que a transação {string} tem os seguintes lançamentos:")]
    public void GivenQueATransacaoTemOsSeguintesLancamentos(string transacao, DataTable table)
    {
        _transacoesFixture.AdicionaLancamentos(transacao, table.CreateItemsOf<LancamentoData>());
    }

    [Given("que existe a transação {string} sem finanças e com os seguintes lançamentos:")]
    public void GivenQueExisteATransacaoSemFinancas(string transacao, DataTable table)
    {
        _transacoesFixture.AdicionaTransacao(transacao, []);

        _transacoesFixture.AdicionaLancamentos(transacao, table.CreateItemsOf<LancamentoData>());
    }
}
