using Real.Drivers;
using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class CategoriasStepDefinitions
{
    private readonly CategoriasFixture _categoriasFixture;

    private readonly ConsultasStatelessDriver _consultasDriver;

    private ICollection<string> _categorias = [];

    public CategoriasStepDefinitions(CategoriasFixture categoriasFixture, ConsultasStatelessDriver consultasDriver)
    {
        _categoriasFixture = categoriasFixture;

        _consultasDriver = consultasDriver;
    }

    [Given("que existem as seguintes categorias:")]
    public void GivenQueExistemAsSeguintesCategorias(DataTable table)
    {
        _categoriasFixture.AdicionaCategorias(table.CreateItemsOf<CategoriaData>());
    }

    [When("eu consultar as categorias")]
    public async Task WhenEuConsultarAsCategorias()
    {
        _categorias = await _consultasDriver.ConsultaCategorias();
    }

    [Then("as categorias deverão ser:")]
    public void ThenAsCategoriasDeveraoSer(DataTable table)
    {
        _categorias.Should().Equal(table.Rows.Select(x => x["Nome"]));
    }
}
