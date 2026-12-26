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
            ValorOriginal = lancamento.Valor,
            ContaId = lancamento.ContaId,
            Conta = lancamento.Conta.ToModel()
        };
    }
}
