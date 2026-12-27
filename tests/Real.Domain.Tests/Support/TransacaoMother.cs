using Real.Models;

namespace Real.Support;

/// <summary>
/// Cria transações de 10/02/2025, com um lançamento por mês, a partir de 10/03/2025.
/// </summary>
internal static class TransacaoMother
{
    public static Transacao Cria(decimal[] financas, decimal[] lancamentos, string descricao = "Compra")
    {
        var transacao = new Transacao
        {
            Descricao = descricao,
            Data = new DateOnly(2025, 2, 10),
            Financas = financas.Select(CriaFinanca).ToList(),
            Lancamentos = lancamentos.Select(CriaLancamento).ToList()
        };

        LigaDeVolta(transacao);

        return transacao;
    }

    // Ao ler do banco, quem faz isso é o EF.
    private static void LigaDeVolta(Transacao transacao)
    {
        foreach (var financa in transacao.Financas)
        {
            financa.Transacao = transacao;
        }

        foreach (var lancamento in transacao.Lancamentos)
        {
            lancamento.Transacao = transacao;
        }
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
