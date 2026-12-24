using Real.Data;
using Real.Models;

namespace Real;

public static class TestData
{
    public const string Ano = "2030";

    public const string Mes = Ano + "-01";

    public const string Categoria = "Categoria fictícia";

    public const string Conta = "Conta fictícia";

    public static void Adiciona(RealDbContext db)
    {
        var categoria = new Categoria
        {
            Id = "ficticia",
            Nome = Categoria,
            AplicaDespesa = true,
            Ordem = 1000,
            Ativa = true,
            IconId = "shop"
        };

        var conta = new Conta
        {
            Id = Guid.NewGuid(),
            Nome = Conta,
            TipoContaId = TipoContaEnum.ContaDebito,
            Ordem = 1000,
            Ativa = true
        };

        db.Add(new Financa
        {
            Id = Guid.NewGuid(),
            Descricao = "Finança fictícia",
            Categoria = categoria,
            Conta = conta,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            Competencia = DateOnly.Parse(Mes + "-01"),
            Data = DateTime.Parse(Mes + "-10"),
            Valor = -123.45m
        });

        db.SaveChanges();
    }
}
