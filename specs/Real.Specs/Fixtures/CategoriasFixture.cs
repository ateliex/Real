using Real.Data;

namespace Real.Fixtures;

/// <summary>
/// Monta as categorias dos cenários. Como no Seed, só grava os dados, sem validar nada.
/// </summary>
public class CategoriasFixture
{
    private readonly RealDbContext _db;

    public CategoriasFixture(RealDbContext db)
    {
        _db = db;
    }

    public void AdicionaCategorias(IEnumerable<CategoriaData> categorias)
    {
        _db.AddRange(categorias.Select(CriaCategoria));

        _db.SaveChanges();
    }

    public Categoria ObtemCategoria(string nome)
    {
        return _db.Categorias.SingleOrDefault(x => x.Nome == nome)
            ?? throw new ArgumentException($"O cenário não tem a categoria '{nome}'.");
    }

    private static Categoria CriaCategoria(CategoriaData categoria)
    {
        return new Categoria
        {
            Id = categoria.Nome,
            Nome = categoria.Nome,
            AplicaReceita = categoria.Tipo is TipoCategoriaEnum.Receita or TipoCategoriaEnum.Ambos,
            AplicaDespesa = categoria.Tipo is TipoCategoriaEnum.Despesa or TipoCategoriaEnum.Ambos,
            Ordem = categoria.Ordem,
            Ativa = categoria.Situacao == SituacaoEnum.Ativa,
            IconId = "p-circle"
        };
    }
}
