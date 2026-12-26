using Real.Drivers;

namespace Real.StepDefinitions;

[Binding]
public class ApuracaoPorContaStepDefinitions
{
    private readonly ApuracoesStatelessDriver _apuracoesDriver;

    private ApuracaoContasOutput _apuracao = null!;

    public ApuracaoPorContaStepDefinitions(ApuracoesStatelessDriver apuracoesDriver)
    {
        _apuracoesDriver = apuracoesDriver;
    }

    [When("eu apurar {mes} por conta, em regime de {regime}")]
    public async Task WhenEuApurarOMesPorConta(DateOnly mes, RegimeApuracaoEnum regime)
    {
        _apuracao = await _apuracoesDriver.ApuraContasDoMes(mes, regime);
    }

    [Then("a apuração por conta deverá ser:")]
    public void ThenAApuracaoPorContaDeveraSer(DataTable table)
    {
        table.CompareToInstance(_apuracao);
    }

    [Then("a apuração de cada conta deverá ser:")]
    public void ThenAApuracaoDeCadaContaDeveraSer(DataTable table)
    {
        table.CompareToSet(_apuracao.Contas);
    }
}
