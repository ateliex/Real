using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class PrevisoesStepDefinitions
{
    private readonly PrevisoesFixture _previsoesFixture;

    public PrevisoesStepDefinitions(PrevisoesFixture previsoesFixture)
    {
        _previsoesFixture = previsoesFixture;
    }

    [Given("que existem as seguintes previsões:")]
    public void GivenQueExistemAsSeguintesPrevisoes(DataTable table)
    {
        _previsoesFixture.AdicionaPrevisoes(table.CreateItemsOf<PrevisaoData>());
    }
}
