using Real.Drivers;
using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class ContasStepDefinitions
{
    private readonly ContasFixture _contasFixture;

    private readonly ConsultasStatelessDriver _consultasDriver;

    private ICollection<string> _contas = [];

    public ContasStepDefinitions(ContasFixture contasFixture, ConsultasStatelessDriver consultasDriver)
    {
        _contasFixture = contasFixture;

        _consultasDriver = consultasDriver;
    }

    [Given("que existem as seguintes contas:")]
    public void GivenQueExistemAsSeguintesContas(DataTable table)
    {
        _contasFixture.AdicionaContas(table.CreateItemsOf<ContaData>());
    }

    [When("eu consultar as contas")]
    public async Task WhenEuConsultarAsContas()
    {
        _contas = await _consultasDriver.ConsultaContas();
    }

    [Then("as contas deverão ser:")]
    public void ThenAsContasDeveraoSer(DataTable table)
    {
        _contas.Should().Equal(table.Rows.Select(x => x["Nome"]));
    }
}
