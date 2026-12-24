namespace Real.Drivers;

/// <summary>
/// Leva os passos das apurações até a Real.Application.Stateless.
/// </summary>
public class ApuracoesStatelessDriver
{
    private readonly ApuracaoInterface _apuracao;

    public ApuracoesStatelessDriver(ApuracaoInterface apuracao)
    {
        _apuracao = apuracao;
    }

    public async Task<ApuracaoMensalOutput> ApuraCategoriasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracao)
    {
        var apuracao = await _apuracao.ApurarCategoriasPorCompetencia(competencia, regimeApuracao);

        return new ApuracaoMensalOutput
        {
            ValorReceitas = apuracao.ValorReceitas,
            ValorDespesas = apuracao.ValorDespesas,
            ValorSaldo = apuracao.ValorSaldo,
            ValorSaldoAcumulado = apuracao.ValorAcumuladoAnterior,
            ValorSaldoTotal = apuracao.ValorAcumulado,
            Receitas = ComValor(apuracao.Receitas),
            Despesas = ComValor(apuracao.Despesas)
        };
    }

    // A apuração traz todas as categorias; os cenários só listam as que têm valor.
    private static List<ApuracaoCategoriaOutput> ComValor(IEnumerable<ApuracaoCategoriaDataModel> categorias)
    {
        return categorias
            .Where(x => x.Valor != 0)
            .Select(x => new ApuracaoCategoriaOutput
            {
                Nome = x.Categoria.Nome!,
                Total = x.Valor
            })
            .ToList();
    }
}
