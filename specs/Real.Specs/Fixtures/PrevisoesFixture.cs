using Real.Data;

namespace Real.Fixtures;

/// <summary>
/// Monta as previsões dos cenários. Como no Seed, só grava os dados, sem validar nada.
/// </summary>
public class PrevisoesFixture
{
    private readonly RealDbContext _db;

    private readonly CategoriasFixture _categoriasFixture;

    public PrevisoesFixture(RealDbContext db, CategoriasFixture categoriasFixture)
    {
        _db = db;

        _categoriasFixture = categoriasFixture;
    }

    public void AdicionaPrevisoes(IEnumerable<PrevisaoData> previsoes)
    {
        _db.AddRange(previsoes.Select(CriaPrevisao));

        _db.SaveChanges();
    }

    public Previsao CriaPrevisao(PrevisaoData previsao)
    {
        var categoria = _categoriasFixture.ObtemCategoria(previsao.Categoria);

        return new Previsao
        {
            Mes = previsao.Mes,
            Valor = previsao.Valor,
            TipoFinancaId = categoria.AplicaReceita ? TipoFinancaEnum.Receita : TipoFinancaEnum.Despesa,
            CategoriaId = categoria.Id!
        };
    }
}
