using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class ContasStepDefinitions
{
    private readonly ContasFixture _contasFixture;

    public ContasStepDefinitions(ContasFixture contasFixture)
    {
        _contasFixture = contasFixture;
    }

    [Given("que existem as seguintes contas:")]
    public void GivenQueExistemAsSeguintesContas(DataTable table)
    {
        _contasFixture.AdicionaContas(table.CreateItemsOf<ContaData>());
    }
}
