namespace Real.Models;

[Author("Claude Opus 5.6")]
public interface RegistroPrevisaoInterface
{
    Task RegistraPrevisao(PrevisaoInputModel input);
}

[Author("Claude Opus 5.6")]
public class PrevisaoInputModel
{
    public required DateOnly Mes { get; set; }

    public required decimal Valor { get; set; }

    public required TipoFinancaEnum TipoFinancaId { get; set; }

    public required string CategoriaId { get; set; }
}
