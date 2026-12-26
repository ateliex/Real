using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class LancamentoMapper
{
    public static LancamentoDataModel ToModel(this Lancamento lancamento)
    {
        return new LancamentoDataModel
        {
            Id = lancamento.Id,
            TipoLancamentoId = lancamento.TipoLancamentoId,
            TipoRegistroId = lancamento.TipoRegistroId,
            ContaId = lancamento.ContaId,
            Data = lancamento.Data,
            Descricao = lancamento.Descricao,
            Valor = lancamento.Valor,
            Nivel = lancamento.Nivel,
            Ordem = lancamento.Ordem,
            RecorrenciaId = lancamento.RecorrenciaId
        };
    }
}
