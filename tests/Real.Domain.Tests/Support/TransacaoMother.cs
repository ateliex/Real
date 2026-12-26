using Real.Models;

namespace Real.Support;

/// <summary>
/// Cria transações de 10/02/2025, com um lançamento por mês, a partir de 10/03/2025.
/// </summary>
internal static class TransacaoMother
{
    public static Transacao Cria(decimal[] financas, decimal[] lancamentos, string descricao = "Compra")
    {
        return new Transacao
        {
            Descricao = descricao,
            Data = new DateOnly(2025, 2, 10),
            Financas = financas.Select(CriaFinanca).ToList(),
            Lancamentos = lancamentos.Select(CriaLancamento).ToList()
        };
    }

    private static Financa CriaFinanca(decimal valor)
    {
        return new Financa
        {
            Descricao = "Item",
            Competencia = new DateOnly(2025, 2, 1),
            Valor = valor,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            CategoriaId = "mercado"
        };
    }

    private static Lancamento CriaLancamento(decimal valor, int indice)
    {
        return new Lancamento
        {
            Data = new DateOnly(2025, 3, 10).AddMonths(indice),
            Valor = valor,
            ContaId = Guid.NewGuid()
        };
    }
}
