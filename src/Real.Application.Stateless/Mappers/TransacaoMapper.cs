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

    public static TransacaoDataModel ToModel(this Transacao transacao)
    {
        return new TransacaoDataModel
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Data = transacao.Data,
            Financas = transacao.Financas.Select(x => x.ToModel()).ToList(),
            Lancamentos = transacao.Lancamentos.Select(x => x.ToModel()).ToList()
        };
    }

    private static TransacaoFinancaDataModel ToModel(this Financa financa)
    {
        return new TransacaoFinancaDataModel
        {
            Id = financa.Id,
            Descricao = financa.Descricao,
            Competencia = financa.Competencia,
            Valor = financa.Valor,
            TipoFinancaId = financa.TipoFinancaId,
            CategoriaId = financa.CategoriaId,
            Categoria = financa.Categoria.ToModel()
        };
    }

    private static TransacaoLancamentoDataModel ToModel(this Lancamento lancamento)
    {
        return new TransacaoLancamentoDataModel
        {
            Id = lancamento.Id,
            Descricao = lancamento.Descricao,
            Data = lancamento.Data,
            Valor = lancamento.Valor,
            ContaId = lancamento.ContaId,
            Conta = lancamento.Conta.ToModel()
        };
    }
}
