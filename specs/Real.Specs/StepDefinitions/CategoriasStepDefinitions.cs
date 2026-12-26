using Real.Fixtures;
using Real.Support;

namespace Real.StepDefinitions;

[Binding]
public class CategoriasStepDefinitions
{
    private readonly CategoriasFixture _categoriasFixture;

    public CategoriasStepDefinitions(CategoriasFixture categoriasFixture)
    {
        _categoriasFixture = categoriasFixture;
    }

    [Given("que existem as seguintes categorias:")]
    public void GivenQueExistemAsSeguintesCategorias(DataTable table)
    {
        _categoriasFixture.AdicionaCategorias(table.CreateItemsOf<CategoriaData>());
    }
}
