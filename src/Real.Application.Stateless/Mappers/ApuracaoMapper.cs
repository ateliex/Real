using Real.Models;

namespace Real.Mappers;

public static class ApuracaoMapper
{
    public static ApuracaoCategoriasDataModel ToModel(this ApuracaoCategorias apuracaoCategorias)
    {
        return new ApuracaoCategoriasDataModel
        {
            Competencia = apuracaoCategorias.Competencia,
            ValorReceitas = apuracaoCategorias.ValorReceitas,
            ValorDespesas = apuracaoCategorias.ValorDespesas,
            ValorSaldo = apuracaoCategorias.ValorSaldo,
            ValorAcumuladoAnterior = apuracaoCategorias.ValorAcumuladoAnterior,
            ValorAcumulado = apuracaoCategorias.ValorAcumulado,
            Receitas = apuracaoCategorias.Receitas.Select(x => x.ToModel()).ToList(),
            Despesas = apuracaoCategorias.Despesas.Select(x => x.ToModel()).ToList()
        };
    }

    public static ApuracaoCategoriaDataModel ToModel(this ApuracaoCategoria apuracaoCategoria)
    {
        return new ApuracaoCategoriaDataModel
        {
            Competencia = apuracaoCategoria.Competencia,
            CategoriaId = apuracaoCategoria.CategoriaId,
            Categoria = apuracaoCategoria.Categoria.ToModel(),
            Valor = apuracaoCategoria.Valor,
            ValorPrevisto = apuracaoCategoria.ValorPrevisto,
            ValorRealizado = apuracaoCategoria.ValorRealizado,
            ValorTransacoesPrevistas = apuracaoCategoria.ValorTransacoesPrevistas,
            ValorRestante = apuracaoCategoria.ValorRestante,
            ValorExcedente = apuracaoCategoria.ValorExcedente,
            TemPrevisao = apuracaoCategoria.Previsao is not null,
            EstaDentroPrevisto = apuracaoCategoria.EstaDentroPrevisto,
            TemMovimento = apuracaoCategoria.TemMovimento,
            Financas = apuracaoCategoria.Financas.Select(f => f.ToModel()).ToList()
        };
    }

    [Author("Claude Opus 5.6")]
    public static ApuracaoContasDataModel ToModel(this ApuracaoContas apuracaoContas)
    {
        return new ApuracaoContasDataModel
        {
            Competencia = apuracaoContas.Competencia,
            ValorCreditosAReceber = apuracaoContas.ValorCreditosAReceber,
            ValorCreditosAPagar = apuracaoContas.ValorCreditosAPagar,
            ValorSaldo = apuracaoContas.ValorSaldo,
            ValorDebitos = apuracaoContas.ValorDebitos,
            ValorSaldoComDebitos = apuracaoContas.ValorSaldoComDebitos,
            ValorSemConta = apuracaoContas.ValorSemConta,
            ValorAcumuladoAnterior = apuracaoContas.ValorAcumuladoAnterior,
            ValorAcumulado = apuracaoContas.ValorAcumulado,
            CreditosAReceber = apuracaoContas.CreditosAReceber.Select(x => x.ToModel()).ToList(),
            CreditosAPagar = apuracaoContas.CreditosAPagar.Select(x => x.ToModel()).ToList(),
            Debitos = apuracaoContas.Debitos.Select(x => x.ToModel()).ToList(),
            SemConta = apuracaoContas.SemConta.Select(x => x.ToModel()).ToList()
        };
    }

    [Author("Claude Opus 5.6")]
    public static ApuracaoContaDataModel ToModel(this ApuracaoConta apuracaoConta)
    {
        return new ApuracaoContaDataModel
        {
            ContaId = apuracaoConta.ContaId,
            Conta = apuracaoConta.Conta.ToModel(),
            Valor = apuracaoConta.Valor,
            ValorRealizado = apuracaoConta.ValorRealizado,
            ValorTransacoesPrevistas = apuracaoConta.ValorTransacoesPrevistas,
            ValorPago = apuracaoConta.ValorPago,
            ValorPagamentosPrevistos = apuracaoConta.ValorPagamentosPrevistos,
            ValorAntesDosPagamentos = apuracaoConta.ValorAntesDosPagamentos,
            Lancamentos = apuracaoConta.Lancamentos.Select(x => x.ToModel()).ToList()
        };
    }

    public static ICollection<ApuracaoDataModel> ToModel(this ICollection<Apuracao> apuracoes)
    {
        return apuracoes.Select(x => x.ToModel())
            .ToList();
    }

    public static ApuracaoDataModel ToModel(this Apuracao apuracao)
    {
        return new ApuracaoDataModel
        {
            Competencia = apuracao.Competencia,
            StatusId = apuracao.StatusId,
            ValorPorCompetencia = apuracao.ValorPorCompetencia,
            ValorPorData = apuracao.ValorPorData,
            Observacao = apuracao.Observacao
        };
    }
}
