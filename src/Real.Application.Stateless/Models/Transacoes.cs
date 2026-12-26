namespace Real.Models;

[Author("Claude Opus 5.6")]
public interface RegistroTransacaoInterface
{
    Task RegistraTransacao(TransacaoInputModel input);
}

[Author("Claude Opus 5.6")]
public class TransacaoInputModel
{
    public required string Descricao { get; set; }

    public required DateOnly Data { get; set; }

    public required ICollection<FinancaInputModel> Financas { get; set; }

    public required ICollection<LancamentoInputModel> Lancamentos { get; set; }
}

[Author("Claude Opus 5.6")]
public class FinancaInputModel
{
    public required string Descricao { get; set; }

    public required DateOnly Competencia { get; set; }

    public required decimal Valor { get; set; }

    public required TipoFinancaEnum TipoFinancaId { get; set; }

    public required string CategoriaId { get; set; }
}

[Author("Claude Opus 5.6")]
public class LancamentoInputModel
{
    public string? Descricao { get; set; }

    public required DateOnly Data { get; set; }

    public required decimal Valor { get; set; }

    public required Guid ContaId { get; set; }
}
