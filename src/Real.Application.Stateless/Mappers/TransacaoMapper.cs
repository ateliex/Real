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

    /// <summary>
    /// Muda a transação carregada para o que foi preenchido. As finanças e os lançamentos são casados pelo Id. O que a
    /// entrada não traz, como a recorrência e o texto do extrato, continua como estava. A Version passa a ser a que a
    /// pessoa leu.
    /// </summary>
    public static void ApplyTo(this TransacaoInputModel input, Transacao transacao)
    {
        transacao.Descricao = input.Descricao;

        transacao.Data = input.Data;

        Merge(
            existing: transacao.Financas,
            incoming: input.Financas,
            match: (financa, item) => financa.Id == item.Id,
            update: (financa, item) => item.ApplyTo(financa),
            create: item => item.ToEntity());

        Merge(
            existing: transacao.Lancamentos,
            incoming: input.Lancamentos,
            match: (lancamento, item) => lancamento.Id == item.Id,
            update: (lancamento, item) => item.ApplyTo(lancamento),
            create: item => item.ToEntity());

        transacao.Version = input.Version;
    }

    private static void ApplyTo(this FinancaInputModel input, Financa financa)
    {
        financa.Descricao = input.Descricao;

        financa.Competencia = input.Competencia;

        financa.Valor = input.Valor;

        financa.CategoriaId = input.CategoriaId;
    }

    private static void ApplyTo(this LancamentoInputModel input, Lancamento lancamento)
    {
        lancamento.Descricao = input.Descricao;

        lancamento.Data = input.Data;

        lancamento.Valor = input.Valor;

        lancamento.ContaId = input.ContaId;
    }

    public static TransacaoDataModel ToModel(this Transacao transacao)
    {
        return new TransacaoDataModel
        {
            Id = transacao.Id,
            Descricao = transacao.Descricao,
            Data = transacao.Data,
            Financas = transacao.Financas.Select(x => x.ToModel()).ToList(),
            Lancamentos = transacao.Lancamentos.Select(x => x.ToModel()).ToList(),
            Version = transacao.Version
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

    private static void Merge<TEntity, TInput>(
        ICollection<TEntity> existing,
        ICollection<TInput> incoming,
        Func<TEntity, TInput, bool> match,
        Action<TEntity, TInput> update,
        Func<TInput, TEntity> create)
    {
        foreach (var entity in existing.ToList())
        {
            var input = incoming.SingleOrDefault(x => match(entity, x));

            if (input is null)
            {
                existing.Remove(entity);
            }
            else
            {
                update(entity, input);
            }
        }

        var added = incoming.Where(x => !existing.Any(y => match(y, x))).ToList();

        foreach (var input in added)
        {
            existing.Add(create(input));
        }
    }
}
