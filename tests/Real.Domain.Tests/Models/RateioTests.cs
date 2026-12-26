namespace Real.Models;

/// <summary>
/// O rateio só aparece com duas ou mais finanças e dois ou mais lançamentos. É testado por quem o usa, a transação.
/// </summary>
[TestClass]
public class RateioTests
{
    [TestMethod]
    public void Deve_dividir_cada_parcela_na_proporcao_das_financas()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40, -10], lancamentos: [-65, -65]);

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-40, -20, -5], [-40, -20, -5] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_deixar_o_centavo_que_sobra_com_a_financa_mais_cara()
    {
        var transacao = TransacaoMother.Cria(financas: [-79.95m, -20.05m], lancamentos: [-50, -50]);

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-39.98m, -10.02m], [-39.97m, -10.03m] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_ratear_na_ordem_das_datas_quando_os_lancamentos_vem_fora_de_ordem()
    {
        var transacao = TransacaoMother.Cria(financas: [-79.95m, -20.05m], lancamentos: [-50, -50]);

        transacao.Lancamentos = transacao.Lancamentos.Reverse().ToList();

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-39.98m, -10.02m], [-39.97m, -10.03m] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_dividir_igual_quando_o_banco_devolve_as_financas_em_outra_ordem()
    {
        var transacao = TransacaoMother.Cria(financas: [-50, -50, -50], lancamentos: [-50, -50, -50]);

        foreach (var (indice, financa) in transacao.Financas.Index())
        {
            financa.Id = new Guid(indice, 0, 0, new byte[8]);
        }

        var antes = PartesPorFinanca(transacao);

        transacao.Financas = transacao.Financas.Reverse().ToList();

        PartesPorFinanca(transacao).Should().Equal(antes);
    }

    [TestMethod]
    public void Deve_deixar_o_estorno_com_o_lancamento_que_o_devolveu()
    {
        var transacao = TransacaoMother.Cria(financas: [-100, 90], lancamentos: [-100, 90]);

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-100], [90] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_abater_o_desconto_da_compra_quando_tambem_ha_estorno()
    {
        var transacao = TransacaoMother.Cria(financas: [-200, 10, 50], lancamentos: [-190, 50]);

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-200, 1.67m, 8.33m], [8.33m, 41.67m] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_somar_o_valor_de_cada_financa_quando_todas_somam_zero()
    {
        var transacao = TransacaoMother.Cria(financas: [-50, 50], lancamentos: [-30, 30]);

        PartesPorLancamento(transacao).Should().BeEquivalentTo(
            new decimal[][] { [-50, 20], [30] },
            x => x.WithStrictOrdering());
    }

    [TestMethod]
    public void Deve_ficar_dentro_do_valor_da_financa_ou_do_lancamento_em_compras_sorteadas()
    {
        var sorteio = new Random(2025);

        for (var i = 0; i < 2000; i++)
        {
            var transacao = SorteiaTransacao(sorteio);

            var maiorLancamento = transacao.Lancamentos.ToLookup(MesDe, x => Math.Abs(x.Valor));

            transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa).Should().OnlyContain(
                x => Math.Abs(x.Valor) <= Math.Max(Math.Abs(x.Financa.Valor), maiorLancamento[x.Mes].Single()));
        }
    }

    [TestMethod]
    public void Deve_somar_o_valor_de_cada_financa_e_de_cada_lancamento_em_compras_sorteadas()
    {
        var sorteio = new Random(2025);

        for (var i = 0; i < 2000; i++)
        {
            var transacao = SorteiaTransacao(sorteio);

            var financas = transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa);

            var lancamentos = transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia);

            SomaPor(financas, x => x.Financa, x => x.Valor).Should().Equal(transacao.Financas.ToDictionary(x => x, x => x.Valor));

            SomaPor(financas, x => x.Mes, x => x.Valor).Should().Equal(transacao.Lancamentos.ToDictionary(x => MesDe(x), x => x.Valor));

            SomaPor(lancamentos, x => x.Lancamento, x => x.Valor).Should().Equal(transacao.Lancamentos.ToDictionary(x => x, x => x.Valor));

            lancamentos.Sum(x => x.Valor).Should().Be(transacao.Financas.Sum(x => x.Valor));

            transacao.ApuraFinancas(RegimeApuracaoEnum.Competencia).Should().OnlyContain(x => x.ValoresPorConta.Sum(y => y.Valor) == x.Valor);

            transacao.ApuraLancamentos(RegimeApuracaoEnum.Caixa).Should().OnlyContain(x => x.ValoresPorCategoria.Sum(y => y.Valor) == x.Valor);
        }
    }

    [TestMethod]
    [DataRow(1, 1, false, DisplayName = "Um item, à vista")]
    [DataRow(1, 3, false, DisplayName = "Um item, em parcelas")]
    [DataRow(3, 1, false, DisplayName = "Vários itens, à vista")]
    [DataRow(3, 2, true, DisplayName = "Vários itens, em parcelas")]
    public void Deve_ter_rateio_so_quando_ha_varios_itens_e_varios_lancamentos(int financas, int lancamentos, bool esperado)
    {
        var transacao = TransacaoMother.Cria(
            financas: Enumerable.Repeat(-30m, financas).ToArray(),
            lancamentos: Enumerable.Repeat(-30m, lancamentos).ToArray());

        transacao.TemRateio.Should().Be(esperado);
    }

    // Uma linha para cada mês, com a parte de cada finança.
    private static decimal[][] PartesPorLancamento(Transacao transacao)
    {
        return transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa)
            .GroupBy(x => x.Mes)
            .Select(x => x.Select(y => y.Valor).ToArray())
            .ToArray();
    }

    private static Dictionary<(DateOnly, Guid), decimal> PartesPorFinanca(Transacao transacao)
    {
        return transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa).ToDictionary(x => (x.Mes, x.Financa.Id), x => x.Valor);
    }

    // Valores em centavos, com um desconto ou um estorno de vez em quando. A última parcela completa o total.
    private static Transacao SorteiaTransacao(Random sorteio)
    {
        var financas = Enumerable.Range(0, sorteio.Next(1, 7))
            .Select(x => (sorteio.Next(5) == 0 ? 1 : -1) * sorteio.Next(1, 50_000) / 100m)
            .ToArray();

        var parcelas = Enumerable.Range(0, sorteio.Next(0, 24))
            .Select(x => (sorteio.Next(5) == 0 ? 1 : -1) * sorteio.Next(1, 20_000) / 100m)
            .ToArray();

        return TransacaoMother.Cria(financas, lancamentos: [.. parcelas, financas.Sum() - parcelas.Sum()]);
    }

    private static Dictionary<TKey, decimal> SomaPor<T, TKey>(IEnumerable<T> itens, Func<T, TKey> chave, Func<T, decimal> valor)
        where TKey : notnull
    {
        return itens.GroupBy(chave).ToDictionary(x => x.Key, x => x.Sum(valor));
    }

    private static DateOnly MesDe(Lancamento lancamento)
    {
        return new DateOnly(lancamento.Data.Year, lancamento.Data.Month, 1);
    }
}
