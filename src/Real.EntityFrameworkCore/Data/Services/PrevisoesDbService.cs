using Microsoft.EntityFrameworkCore;
using Real.Models;
using Real.Repositories;

namespace Real.Data.Services;

/// <summary>
/// Vale para o SQLite e para o SQL Server.
/// </summary>
public class PrevisoesDbService : PrevisoesRepositoryInterface
{
    private readonly RealDbContext _db;

    public PrevisoesDbService(RealDbContext db)
    {
        _db = db;
    }

    public async Task<ICollection<Previsao>> ConsultaPrevisoes(DateOnly inicio, DateOnly fim)
    {
        return await _db.Previsoes
            .Where(x => x.Mes >= inicio && x.Mes < fim)
            .ToListAsync();
    }

    public async Task<Previsao?> ObtemPrevisaoOrDefault(string categoriaId, DateOnly mes)
    {
        return await _db.Previsoes
            .Include(x => x.Categoria)
            .FirstOrDefaultAsync(x => x.CategoriaId == categoriaId && x.Mes == mes);
    }

    public async Task Adiciona(Previsao previsao)
    {
        _db.Previsoes.Add(previsao);

        await _db.SaveChangesAsync();
    }
}
