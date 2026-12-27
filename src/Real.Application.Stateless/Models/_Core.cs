namespace Real.Models;

public class ContaDataModel
{
    public Guid Id { get; set; }

    public required string Nome { get; set; }

    public TipoContaEnum TipoContaId { get; set; }

    public int? Ordem { get; set; }

    public bool Ativa { get; set; }

    public virtual ICollection<LancamentoDataModel> Lancamentos { get; set; }

    public string? Pessoa { get; set; }
}

[Author("Claude Opus 5.6")]
public class LancamentoDataModel
{
    public Guid Id { get; set; }

    public Guid TransacaoId { get; set; }

    public required string Descricao { get; set; }

    /// <summary>
    /// Dia do lançamento, nos dois regimes.
    /// </summary>
    public DateOnly Data { get; set; }

    /// <summary>
    /// Valor que conta no mês. Em competência, é a parte do lançamento nas finanças do mês.
    /// </summary>
    public decimal Valor { get; set; }

    /// <summary>
    /// Valor inteiro do lançamento, quando só uma parte dele conta no mês.
    /// </summary>
    public decimal? ValorAntesDoRateio { get; set; }

    public bool EhRecorrente { get; set; }

    public required ContaDataModel Conta { get; set; }

    public Guid ContaId { get; set; }

    /// <summary>
    /// Quanto é de cada categoria e competência, da maior parte para a menor. Fica vazia quando a transação só move dinheiro
    /// entre contas.
    /// </summary>
    public required ICollection<ValorPorCategoriaDataModel> ValoresPorCategoria { get; set; }
}

[Author("Claude Opus 5.6")]
public class ValorPorCategoriaDataModel
{
    public required CategoriaDataModel Categoria { get; set; }

    public required string CategoriaId { get; set; }

    public DateOnly Competencia { get; set; }

    public decimal Valor { get; set; }
}
