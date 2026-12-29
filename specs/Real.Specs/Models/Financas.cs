namespace Real.Models;

/// <summary>
/// Transação com uma finança e um lançamento.
/// </summary>
public class TransacaoData
{
    public required string Descricao { get; set; }

    public required string Categoria { get; set; }

    public DateOnly Competencia { get; set; }

    public decimal Valor { get; set; }

    public required string Conta { get; set; }

    public DateOnly Data { get; set; }
}

public class TransacaoRegistradaData : TransacaoData
{
    public TipoFinancaEnum Tipo { get; set; }
}

public class FinancaData
{
    public required string Descricao { get; set; }

    public required string Categoria { get; set; }

    public DateOnly Competencia { get; set; }

    public decimal Valor { get; set; }
}

public class LancamentoData
{
    public required string Conta { get; set; }

    public DateOnly Data { get; set; }

    public decimal Valor { get; set; }
}

public class PrevisaoData
{
    public required string Categoria { get; set; }

    public DateOnly Mes { get; set; }

    public decimal Valor { get; set; }
}
