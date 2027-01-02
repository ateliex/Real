namespace Real.Models;

[Author("Claude Opus 5.6")]
public interface RegistroTransacaoInterface
{
    /// <summary>
    /// Devolve o Id da transação registrada.
    /// </summary>
    Task<Guid> RegistraTransacao(TransacaoInputModel input);
}

[Author("Claude Opus 5.6")]
public class TransacaoInputModel
{
    public required string Descricao { get; set; }

    public required DateOnly Data { get; set; }

    public required ICollection<FinancaInputModel> Financas { get; set; }

    public required ICollection<LancamentoInputModel> Lancamentos { get; set; }

    /// <summary>
    /// Na correção, diz qual versão da transação a pessoa leu. No registro, fica vazia.
    /// </summary>
    public byte[]? Version { get; set; }
}

[Author("Claude Opus 5.6")]
public class FinancaInputModel
{
    /// <summary>
    /// Na correção, diz qual finança muda. Na finança nova, fica vazio.
    /// </summary>
    public Guid? Id { get; set; }

    public required string Descricao { get; set; }

    public required DateOnly Competencia { get; set; }

    public required decimal Valor { get; set; }

    public required string CategoriaId { get; set; }
}

[Author("Claude Opus 5.6")]
public class LancamentoInputModel
{
    /// <summary>
    /// Na correção, diz qual lançamento muda. No lançamento novo, fica vazio.
    /// </summary>
    public Guid? Id { get; set; }

    public string? Descricao { get; set; }

    public required DateOnly Data { get; set; }

    public required decimal Valor { get; set; }

    public required Guid ContaId { get; set; }
}

[Author("Claude Opus 5.6")]
public interface ConsultaTransacaoInterface
{
    /// <summary>
    /// Devolve a transação inteira, com todas as finanças e todos os lançamentos.
    /// </summary>
    Task<TransacaoDataModel> ConsultaTransacao(Guid id);
}

[Author("Claude Opus 5.6")]
public class TransacaoDataModel
{
    public Guid Id { get; set; }

    public required string Descricao { get; set; }

    /// <summary>
    /// Dia da compra ou do recebimento. O dia em que a conta se move fica no lançamento.
    /// </summary>
    public DateOnly Data { get; set; }

    public required ICollection<TransacaoFinancaDataModel> Financas { get; set; }

    public required ICollection<TransacaoLancamentoDataModel> Lancamentos { get; set; }

    /// <summary>
    /// Volta na correção, para dizer qual versão da transação a pessoa leu.
    /// </summary>
    public byte[]? Version { get; set; }
}

/// <summary>
/// A finança como foi registrada. Quanto dela conta em cada mês, quem diz é a FinancaDataModel, da apuração.
/// </summary>
[Author("Claude Opus 5.6")]
public class TransacaoFinancaDataModel
{
    public Guid Id { get; set; }

    public required string Descricao { get; set; }

    public DateOnly Competencia { get; set; }

    public decimal Valor { get; set; }

    public TipoFinancaEnum TipoFinancaId { get; set; }

    public required CategoriaDataModel Categoria { get; set; }

    public required string CategoriaId { get; set; }
}

/// <summary>
/// O lançamento como foi registrado. Quanto dele conta em cada mês, quem diz é o LancamentoDataModel, da apuração.
/// </summary>
[Author("Claude Opus 5.6")]
public class TransacaoLancamentoDataModel
{
    public Guid Id { get; set; }

    public string? Descricao { get; set; }

    public DateOnly Data { get; set; }

    public decimal Valor { get; set; }

    public required ContaDataModel Conta { get; set; }

    public Guid ContaId { get; set; }
}

[Author("Claude Opus 5.6")]
public interface CorrecaoTransacaoInterface
{
    /// <summary>
    /// Deixa a transação inteira como a entrada diz. As finanças e os lançamentos são casados pelo Id: muda o que existe,
    /// entra o novo e sai o que falta. Recusa se a transação mudou depois da consulta.
    /// </summary>
    Task CorrigeTransacao(Guid id, TransacaoInputModel input);
}

[Author("Claude Opus 5.6")]
public interface ExclusaoTransacaoInterface
{
    /// <summary>
    /// Exclui a transação inteira, com todas as finanças e todos os lançamentos. Vale mesmo se ela mudou ou já foi excluída
    /// depois da consulta.
    /// </summary>
    Task ExcluiTransacao(Guid id);
}
