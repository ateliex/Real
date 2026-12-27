using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class LancamentoMapper
{
    public static LancamentoDataModel ToModel(this ApuracaoLancamento apuracaoLancamento)
    {
        var lancamento = apuracaoLancamento.Lancamento;

        return new LancamentoDataModel
        {
            Id = lancamento.Id,
            TransacaoId = lancamento.TransacaoId,
            Descricao = lancamento.Descricao ?? lancamento.Transacao.Descricao,
            Data = lancamento.Data,
            Valor = apuracaoLancamento.Valor,
            ValorAntesDoRateio = apuracaoLancamento.ValorAntesDoRateio,
            EhRecorrente = lancamento.Transacao.RecorrenciaId.HasValue,
            ContaId = lancamento.ContaId,
            Conta = lancamento.Conta.ToModel(),
            ValoresPorCategoria = apuracaoLancamento.ValoresPorCategoria.Select(x => x.ToModel()).ToList()
        };
    }

    private static ValorPorCategoriaDataModel ToModel(this (Categoria Categoria, DateOnly Competencia, decimal Valor) valorPorCategoria)
    {
        return new ValorPorCategoriaDataModel
        {
            CategoriaId = valorPorCategoria.Categoria.Id,
            Categoria = valorPorCategoria.Categoria.ToModel(),
            Competencia = valorPorCategoria.Competencia,
            Valor = valorPorCategoria.Valor
        };
    }
}
