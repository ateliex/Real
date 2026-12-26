using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class TransacaoMapper
{
    public static Transacao ToEntity(this TransacaoInputModel input)
    {
        return new Transacao
        {
            Descricao = input.Descricao,
            Data = input.Data,
            Financas = input.Financas.Select(x => x.ToEntity()).ToList(),
            Lancamentos = input.Lancamentos.Select(x => x.ToEntity()).ToList()
        };
    }

    public static Financa ToEntity(this FinancaInputModel input)
    {
        return new Financa
        {
            Descricao = input.Descricao,
            Competencia = input.Competencia,
            Valor = input.Valor,
            TipoFinancaId = input.TipoFinancaId,
            CategoriaId = input.CategoriaId
        };
    }

    public static Lancamento ToEntity(this LancamentoInputModel input)
    {
        return new Lancamento
        {
            Descricao = input.Descricao,
            Data = input.Data,
            Valor = input.Valor,
            ContaId = input.ContaId
        };
    }
}
