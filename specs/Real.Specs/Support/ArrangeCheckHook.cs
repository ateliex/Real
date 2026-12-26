using Real.Data;

namespace Real.Support;

/// <summary>
/// Confere as transações montadas, depois do último Dado e antes do Quando. Se a tabela do cenário estiver errada, ele
/// falha com esse motivo, e não com um valor errado na apuração.
/// </summary>
[Binding]
public class ArrangeCheckHook
{
    private readonly ScenarioContext _scenarioContext;

    private readonly RealDbContext _db;

    public ArrangeCheckHook(ScenarioContext scenarioContext, RealDbContext db)
    {
        _scenarioContext = scenarioContext;

        _db = db;
    }

    [BeforeScenarioBlock]
    public void CheckBeforeWhen()
    {
        if (_scenarioContext.CurrentScenarioBlock == ScenarioBlock.When)
        {
            CheckTransacoes();
        }
    }

    private void CheckTransacoes()
    {
        var divergencias = new ConferenciaService().ConferirTransacoes(_db.Transacoes.Local);

        if (divergencias.Count > 0)
        {
            var motivos = divergencias.Select(x => $"na transação '{x.Transacao.Descricao}', {x.Motivo}");

            throw new ArgumentException($"O cenário foi montado errado: {string.Join("; ", motivos)}.");
        }
    }
}
