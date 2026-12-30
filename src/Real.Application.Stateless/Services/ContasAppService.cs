using Real.Mappers;
using Real.Models;
using Real.Repositories;

namespace Real.Services;

[Author("Claude Opus 5.6")]
public class ContasAppService : ConsultaContasInterface
{
    private readonly ContasRepositoryInterface _contasRepository;

    public ContasAppService(ContasRepositoryInterface contasRepository)
    {
        _contasRepository = contasRepository;
    }

    public async Task<ICollection<ContaDataModel>> ConsultaContas()
    {
        var contas = await _contasRepository.ObtemContas();

        return contas
            .Where(x => x.Ativa)
            .OrderBy(x => x.Ordem)
            .ThenBy(x => x.Nome)
            .Select(x => x.ToModel())
            .ToList();
    }
}
