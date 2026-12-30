using Microsoft.EntityFrameworkCore;
using Real.Data;
using Real.Mappers;
using Real.Models;
using Real.Repositories;
using System;
using System.Collections.Generic;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Services;

public class CategoriaAppService :
    ConsultaCategoriasInterface,
    CadastroCategoriaInterface,
    ExclusaoCategoriaInterface
{
    private readonly RealDbContext _db;
    private readonly CategoriasRepositoryInterface _categoriasRepository;

    public CategoriaAppService(
        RealDbContext db,
        CategoriasRepositoryInterface categoriasRepository)
    {
        _db = db;
        _categoriasRepository = categoriasRepository;
    }

    [Author("Claude Opus 5.6")]
    public async Task<ICollection<CategoriaDataModel>> ConsultaCategorias()
    {
        var categorias = await _categoriasRepository.ObtemCategorias();

        // Sem a situação informada, a categoria está ativa.
        return categorias
            .Where(x => x.Ativa != false)
            .OrderBy(x => x.Ordem)
            .ThenBy(x => x.Nome)
            .Select(x => x.ToModel())
            .ToList();
    }

    public async Task<CategoriaDataModel> ConsultaCategoria(string id)
    {
        var categoria = await _db.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (categoria == default)
        {
            throw new EntityNotFoundException<Categoria>($"Id '{id}'");
        }

        return categoria.ToModel();
    }

    public async Task CadastraCategoria(CategoriaInputModel input)
    {
        var categoria = new Categoria()
        {
            Id = input.Id,
            Nome = input.Nome,
            AplicaReceita = input.AplicaReceita,
            AplicaDespesa = input.AplicaDespesa,
            Ordem = input.Ordem,
            Ativa = input.Ativa,
            IconId = input.BiIcon,
            CategoriaPaiId = input.CategoriaPaiId
        };

        await _categoriasRepository.Adiciona(categoria);
    }

    public async Task AtualizaCategoria(CategoriaInputModel input)
    {
        var categoriaExistente = await _categoriasRepository.ObtemCategoria(input.Id);

        categoriaExistente.Nome = input.Nome;

        await _categoriasRepository.Atualiza(categoriaExistente);
    }

    public async Task ExcluiCategoria(string id)
    {
        var categoria = await _categoriasRepository.ObtemCategoria(id);

        await _categoriasRepository.Exclui(categoria);
    }
}
