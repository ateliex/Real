using Real.Drivers;

namespace Real.StepDefinitions;

[Binding]
public class ApuracaoPorCategoriaStepDefinitions
{
    private readonly ApuracoesStatelessDriver _apuracoesDriver;

    private ApuracaoCategoriasOutput _apuracao = null!;

    public ApuracaoPorCategoriaStepDefinitions(ApuracoesStatelessDriver apuracoesDriver)
    {
        _apuracoesDriver = apuracoesDriver;
    }

    [When("eu apurar o ano de {int} por categoria, em regime de {regime}")]
    public async Task WhenEuApurarOAnoPorCategoria(int ano, RegimeApuracaoEnum regime)
    {
        _apuracao = await _apuracoesDriver.ApuraCategoriasDoAno(ano, regime);
    }

    [When("eu apurar {mes} por categoria, em regime de {regime}")]
    public async Task WhenEuApurarOMesPorCategoria(DateOnly mes, RegimeApuracaoEnum regime)
    {
        _apuracao = await _apuracoesDriver.ApuraCategoriasDoMes(mes, regime);
    }

    [Then("a apuração por categoria deverá ser:")]
    public void ThenAApuracaoPorCategoriaDeveraSer(DataTable table)
    {
        table.CompareToInstance(_apuracao);
    }

    [Then("a apuração de cada categoria deverá ser:")]
    public void ThenAApuracaoDeCadaCategoriaDeveraSer(DataTable table)
    {
        table.CompareToSet(_apuracao.Categorias);
    }

    [Then("a apuração da categoria {string} deverá ser:")]
    public void ThenAApuracaoDaCategoriaDeveraSer(string categoria, DataTable table)
    {
        table.CompareToInstance(_apuracao.Categorias.Single(x => x.Categoria == categoria));
    }
}
