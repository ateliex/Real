using Real.Models;

namespace Real.Repositories;

[Author("Claude Opus 5.6")]
public interface PrevisoesRepositoryInterface
{
    /// <summary>
    /// Consulta as previsões do mês de início até o anterior ao de fim.
    /// </summary>
    Task<ICollection<Previsao>> ConsultaPrevisoes(DateOnly inicio, DateOnly fim);

    Task<Previsao?> ObtemPrevisaoOrDefault(string categoriaId, DateOnly mes);

    Task Adiciona(Previsao previsao);
}
