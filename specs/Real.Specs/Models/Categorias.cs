namespace Real.Models;

public class CategoriaData
{
    public required string Nome { get; set; }

    public TipoCategoriaEnum Tipo { get; set; }

    public int Ordem { get; set; }

    public SituacaoEnum Situacao { get; set; }
}

public enum TipoCategoriaEnum
{
    Receita,
    Despesa,
    Ambos
}
