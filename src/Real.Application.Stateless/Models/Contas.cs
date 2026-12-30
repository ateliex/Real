namespace Real.Models;

[Author("Claude Opus 5.6")]
public interface ConsultaContasInterface
{
    /// <summary>
    /// Devolve as contas ativas, na ordem do cadastro e, no empate, pelo nome.
    /// </summary>
    Task<ICollection<ContaDataModel>> ConsultaContas();
}
