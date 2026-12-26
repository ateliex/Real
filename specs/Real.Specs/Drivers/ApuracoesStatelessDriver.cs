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

    public async Task<ApuracaoCategoriasOutput> ApuraCategoriasDoAno(int ano, RegimeApuracaoEnum regimeApuracao)
    {
        return Converte(await _apuracao.ApurarCategoriasDoAno(ano, regimeApuracao));
    }

    public async Task<ApuracaoCategoriasOutput> ApuraCategoriasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracao)
    {
        return Converte(await _apuracao.ApurarCategoriasDoMes(competencia, regimeApuracao));
    }

    public async Task<ApuracaoContasOutput> ApuraContasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracao)
    {
        return Converte(await _apuracao.ApurarContasDoMes(competencia, regimeApuracao));
    }

    private static ApuracaoCategoriasOutput Converte(ApuracaoCategoriasDataModel apuracao)
    {
        return new ApuracaoCategoriasOutput
        {
            Receitas = apuracao.ValorReceitas,
            Despesas = apuracao.ValorDespesas,
            Saldo = apuracao.ValorSaldo,
            Acumulado = apuracao.ValorAcumuladoAnterior,
            Total = apuracao.ValorAcumulado,
            Categorias = apuracao.Receitas.Concat(apuracao.Despesas).Select(Converte).ToList()
        };
    }

    private static ApuracaoCategoriaOutput Converte(ApuracaoCategoriaDataModel apuracao)
    {
        return new ApuracaoCategoriaOutput
        {
            Categoria = apuracao.Categoria.Nome!,
            Mes = apuracao.Competencia.ToString("MMMM"),
            Previsto = apuracao.ValorPrevisto,
            Realizado = apuracao.ValorRealizado,
            TransacoesPrevistas = apuracao.ValorTransacoesPrevistas,
            Restante = apuracao.ValorRestante,
            Excedente = apuracao.ValorExcedente,
            Valor = apuracao.Valor
        };
    }

    private static ApuracaoContasOutput Converte(ApuracaoContasDataModel apuracao)
    {
        return new ApuracaoContasOutput
        {
            CreditosAReceber = apuracao.ValorCreditosAReceber,
            CreditosAPagar = apuracao.ValorCreditosAPagar,
            Saldo = apuracao.ValorSaldo,
            Debitos = apuracao.ValorDebitos,
            SaldoComDebitos = apuracao.ValorSaldoComDebitos,
            SemConta = apuracao.ValorSemConta,
            Acumulado = apuracao.ValorAcumuladoAnterior,
            Total = apuracao.ValorAcumulado,
            Contas = [.. apuracao.CreditosAReceber.Concat(apuracao.CreditosAPagar).Concat(apuracao.Debitos).Select(Converte), .. LinhaSemConta(apuracao)]
        };
    }

    private static ApuracaoContaOutput Converte(ApuracaoContaDataModel apuracao)
    {
        return new ApuracaoContaOutput
        {
            Conta = apuracao.Conta.Nome,
            Realizado = apuracao.ValorRealizado,
            TransacoesPrevistas = apuracao.ValorTransacoesPrevistas,
            Valor = apuracao.Valor
        };
    }

    // Só existe quando resta alguma previsão.
    private static IEnumerable<ApuracaoContaOutput> LinhaSemConta(ApuracaoContasDataModel apuracao)
    {
        return apuracao.SemConta.Count > 0
            ? [new ApuracaoContaOutput { Conta = "Sem conta", Valor = apuracao.ValorSemConta }]
            : [];
    }
}
