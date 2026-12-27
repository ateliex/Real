using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class FinancaMapper
{
    public static FinancaDataModel ToModel(this ApuracaoFinanca apuracaoFinanca)
    {
        var financa = apuracaoFinanca.Financa;

        return new FinancaDataModel
        {
            Id = financa.Id,
            TransacaoId = financa.TransacaoId,
            Descricao = financa.Descricao,
            Competencia = financa.Competencia,
            Data = apuracaoFinanca.Data,
            Valor = apuracaoFinanca.Valor,
            ValorAntesDoRateio = apuracaoFinanca.ValorAntesDoRateio,
            EhRecorrente = financa.Transacao.RecorrenciaId.HasValue,
            TipoFinancaId = financa.TipoFinancaId,
            CategoriaId = financa.CategoriaId,
            Categoria = financa.Categoria.ToModel(),
            ValoresPorConta = apuracaoFinanca.ValoresPorConta.Select(x => x.ToModel()).ToList()
        };
    }

    private static ValorPorContaDataModel ToModel(this (Conta Conta, decimal Valor) valorPorConta)
    {
        return new ValorPorContaDataModel
        {
            ContaId = valorPorConta.Conta.Id,
            Conta = valorPorConta.Conta.ToModel(),
            Valor = valorPorConta.Valor
        };
    }
}
