using System.DomainModel;

namespace Real.Models;

public enum TipoContaEnum
{
    ContaDebito,
    ContaCreditoAPagar,
    ContaCreditoAReceber
}

public class Conta : Entity
{
    public Guid Id { get; set; }

    public required string Nome { get; set; }

    public TipoContaEnum TipoContaId { get; set; }

    public int? Ordem { get; set; }

    public bool Ativa { get; set; }

    public string? Pessoa { get; set; }
}

/// <summary>
/// Diz quando e em qual conta o dinheiro se move.
/// </summary>
[Author("Claude Opus 5.6")]
public class Lancamento : Entity
{
    public Guid Id { get; set; }

    public string? Descricao { get; set; }

    /// <summary>
    /// Dia em que a conta se move, como o vencimento da fatura.
    /// </summary>
    public required DateOnly Data { get; set; }

    /// <summary>
    /// Valor que está na conta. A diferença para a compra, como juros ou desconto, é uma finança.
    /// </summary>
    public required decimal Valor { get; set; }

    public Conta Conta { get; set; } = null!;

    public required Guid ContaId { get; set; }

    public Transacao Transacao { get; set; } = null!;

    public Guid TransacaoId { get; set; }

    public string? ExtratoId { get; set; }

    public string? ExtratoDescricao { get; set; }
}
