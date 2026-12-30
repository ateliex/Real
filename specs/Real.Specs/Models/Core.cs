namespace Real.Models;

public class ContaData
{
    public required string Nome { get; set; }

    public required string Tipo { get; set; }

    public int Ordem { get; set; }

    public SituacaoEnum Situacao { get; set; }
}

/// <summary>
/// Sem a coluna na tabela, vale o primeiro: a conta ou a categoria está ativa.
/// </summary>
public enum SituacaoEnum
{
    Ativa,
    Inativa
}
