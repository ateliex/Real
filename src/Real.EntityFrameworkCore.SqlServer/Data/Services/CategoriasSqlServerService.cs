using Microsoft.EntityFrameworkCore;
using Real.Models;
using Real.Repositories;
using System;
using System.Collections.Generic;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Data.Services;

public class CategoriasSqlServerService : CategoriasRepositoryInterface
{
    private readonly RealDbContext _db;

    public CategoriasSqlServerService(
        RealDbContext db)
    {
        _db = db;
    }

    public async Task<ICollection<Categoria>> ObtemCategorias()
    {
        var categorias = await _db.Categorias
            .Include(x => x.Icon)
            .ToListAsync();

        return categorias;
    }

    public async Task<Categoria> ObtemCategoria(string id)
    {
        var categoria = await _db.Categorias
            .FirstOrDefaultAsync(x => x.Id == id);

        if (categoria == default)
        {
            throw new EntityNotFoundException<Categoria>($"Id '{id}'");
        }

        return categoria;
    }

    public async Task<Categoria?> ObtemCategoriaOrDefault(string id)
    {
        var categoria = await _db.Categorias
            .FirstOrDefaultAsync(x => x.Id == id);

        return categoria;
    }

    public async Task Adiciona(Categoria categoria)
    {
        _db.Categorias.Add(categoria);

        await _db.SaveChangesAsync();
    }

    public async Task Atualiza(Categoria categoria)
    {
        await _db.SaveChangesAsync();
    }

    public async Task Exclui(Categoria categoria)
    {
        _db.Categorias.Remove(categoria);

        await _db.SaveChangesAsync();
    }
}
