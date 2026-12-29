namespace Real.Models;

[TestClass]
public class TransacaoTests
{
    [TestMethod]
    public void Deve_fechar_quando_as_somas_sao_iguais()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-60, -60]);

        transacao.ObtemDivergencia().Should().BeNull();
    }

    [TestMethod]
    public void Deve_fechar_quando_o_desconto_e_uma_financa()
    {
        var transacao = TransacaoMother.Cria(financas: [-200, 10], lancamentos: [-190]);

        transacao.ObtemDivergencia().Should().BeNull();
    }

    [TestMethod]
    public void Deve_fechar_sem_financas_quando_os_lancamentos_somam_zero()
    {
        var transacao = TransacaoMother.Cria(financas: [], lancamentos: [-130, 130]);

        transacao.ObtemDivergencia().Should().BeNull();
    }

    [TestMethod]
    public void Deve_fechar_quando_as_casas_a_mais_sao_zeros()
    {
        var transacao = TransacaoMother.Cria(financas: [-80.000m], lancamentos: [-80]);

        transacao.ObtemDivergencia().Should().BeNull();
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_quando_as_somas_sao_diferentes()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-110]);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("as finanças somam -120,00 e os lançamentos, -110,00");
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_sem_financas_quando_so_uma_conta_se_move()
    {
        var transacao = TransacaoMother.Cria(financas: [], lancamentos: [-130]);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("as finanças somam 0,00 e os lançamentos, -130,00");
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_de_um_centavo()
    {
        var transacao = TransacaoMother.Cria(financas: [-1000], lancamentos: [-333.33m, -333.33m, -333.33m]);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("as finanças somam -1.000,00 e os lançamentos, -999,99");
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_quando_uma_financa_tem_mais_de_duas_casas()
    {
        var transacao = TransacaoMother.Cria(financas: [-33.333m], lancamentos: [-33.333m]);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("o valor -33,333 tem mais de duas casas decimais");
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_quando_um_lancamento_tem_mais_de_duas_casas()
    {
        var transacao = TransacaoMother.Cria(financas: [-10], lancamentos: [-10.004m]);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("o valor -10,004 tem mais de duas casas decimais");
    }

    [TestMethod]
    public void Deve_apontar_a_divergencia_quando_a_transacao_esta_vazia()
    {
        var transacao = TransacaoMother.Cria(financas: [], lancamentos: []);

        var motivo = transacao.ObtemDivergencia()?.Motivo;

        motivo.Should().Be("não tem finanças nem lançamentos");
    }

    [TestMethod]
    public void Deve_apurar_a_financa_inteira_em_competencia_na_data_da_transacao()
    {
        var transacao = TransacaoMother.Cria(financas: [-300], lancamentos: [-100, -100, -100]);

        var financa = transacao.ApuraFinancas(RegimeApuracaoEnum.Competencia).Single();

        financa.Should().BeEquivalentTo(new { Mes = Dia(1, 2), Data = Dia(10, 2), Valor = -300m });
    }

    [TestMethod]
    public void Deve_apurar_a_financa_em_caixa_na_data_de_cada_lancamento()
    {
        var transacao = TransacaoMother.Cria(financas: [-200], lancamentos: [-150, -50]);

        var financas = transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa);

        financas.Should().BeEquivalentTo(new[]
        {
            new { Mes = Dia(1, 3), Data = Dia(10, 3), Valor = -150m },
            new { Mes = Dia(1, 4), Data = Dia(10, 4), Valor = -50m }
        });
    }

    [TestMethod]
    public void Deve_apurar_o_lancamento_inteiro_em_caixa_na_propria_data()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-120]);

        var lancamento = transacao.ApuraLancamentos(RegimeApuracaoEnum.Caixa).Single();

        lancamento.Should().BeEquivalentTo(new { Mes = Dia(1, 3), Data = Dia(10, 3), Valor = -120m });
    }

    [TestMethod]
    public void Deve_apurar_o_lancamento_em_competencia_no_mes_da_financa_e_na_data_da_transacao()
    {
        var transacao = TransacaoMother.Cria(financas: [-200], lancamentos: [-50, -150]);

        var lancamentos = transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia);

        lancamentos.Should().BeEquivalentTo(new[]
        {
            new { Mes = Dia(1, 2), Data = Dia(10, 2), Valor = -50m },
            new { Mes = Dia(1, 2), Data = Dia(10, 2), Valor = -150m }
        });
    }

    [TestMethod]
    public void Deve_dizer_quanto_da_financa_saiu_de_cada_conta_em_competencia()
    {
        var transacao = TransacaoMother.Cria(financas: [-100], lancamentos: [-20, -70, -10]);

        var (corrente, cartao) = (CriaConta("Conta corrente"), CriaConta("Cartão"));

        AtribuiContas(transacao, corrente, cartao, corrente);

        var financa = transacao.ApuraFinancas(RegimeApuracaoEnum.Competencia).Single();

        financa.ValoresPorConta.Should().Equal((cartao, -70), (corrente, -30));
    }

    [TestMethod]
    public void Deve_dizer_em_caixa_so_a_conta_de_cada_pagamento()
    {
        var transacao = TransacaoMother.Cria(financas: [-100], lancamentos: [-30, -70]);

        var (corrente, cartao) = (CriaConta("Conta corrente"), CriaConta("Cartão"));

        AtribuiContas(transacao, corrente, cartao);

        var financas = transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa);

        financas.Select(x => x.ValoresPorConta.Single()).Should().Equal((corrente, -30), (cartao, -70));
    }

    [TestMethod]
    [DataRow(RegimeApuracaoEnum.Competencia)]
    [DataRow(RegimeApuracaoEnum.Caixa)]
    public void Deve_dizer_quanto_do_lancamento_foi_de_cada_categoria(RegimeApuracaoEnum regime)
    {
        var transacao = TransacaoMother.Cria(financas: [-40, -80, -10], lancamentos: [-65, -65]);

        var (roupa, mercado) = (CriaCategoria("Roupa"), CriaCategoria("Mercado"));

        AtribuiCategorias(transacao, roupa, mercado, mercado);

        var primeiraParcela = transacao.ApuraLancamentos(regime).First();

        primeiraParcela.ValoresPorCategoria.Should().Equal((mercado, Dia(1, 2), -45), (roupa, Dia(1, 2), -20));
    }

    [TestMethod]
    public void Deve_dizer_em_competencia_so_as_categorias_de_cada_mes()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-120]);

        var (mercado, roupa) = (CriaCategoria("Mercado"), CriaCategoria("Roupa"));

        AtribuiCategorias(transacao, mercado, roupa);

        transacao.Financas.Last().Competencia = Dia(1, 3);

        var lancamentos = transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia);

        lancamentos.Select(x => (x.Mes, x.ValoresPorCategoria.Single())).Should().Equal(
            (Dia(1, 2), (mercado, Dia(1, 2), -80)),
            (Dia(1, 3), (roupa, Dia(1, 3), -40)));
    }

    [TestMethod]
    public void Deve_dizer_em_caixa_quanto_do_lancamento_foi_de_cada_competencia()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-120]);

        var mercado = CriaCategoria("Mercado");

        AtribuiCategorias(transacao, mercado, mercado);

        transacao.Financas.Last().Competencia = Dia(1, 3);

        var lancamento = transacao.ApuraLancamentos(RegimeApuracaoEnum.Caixa).Single();

        lancamento.ValoresPorCategoria.Should().Equal((mercado, Dia(1, 2), -80), (mercado, Dia(1, 3), -40));
    }

    [TestMethod]
    public void Deve_dizer_o_valor_inteiro_da_financa_quando_so_uma_parte_dela_foi_paga_no_mes()
    {
        var transacao = TransacaoMother.Cria(financas: [-100, -20], lancamentos: [-60, -60]);

        var financas = transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa);

        financas.Select(x => (x.Mes, x.Valor, x.ValorAntesDoRateio)).Should().BeEquivalentTo(new (DateOnly, decimal, decimal?)[]
        {
            (Dia(1, 3), -50, -100),
            (Dia(1, 3), -10, -20),
            (Dia(1, 4), -50, -100),
            (Dia(1, 4), -10, -20)
        });
    }

    [TestMethod]
    public void Deve_dizer_o_valor_inteiro_do_lancamento_quando_so_uma_parte_dele_e_do_mes()
    {
        var transacao = TransacaoMother.Cria(financas: [-80, -40], lancamentos: [-60, -60]);

        transacao.Financas.Last().Competencia = Dia(1, 3);

        var lancamentos = transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia);

        lancamentos.Select(x => (x.Mes, x.Valor, x.ValorAntesDoRateio)).Should().BeEquivalentTo(new (DateOnly, decimal, decimal?)[]
        {
            (Dia(1, 2), -40, -60),
            (Dia(1, 2), -40, -60),
            (Dia(1, 3), -20, -60),
            (Dia(1, 3), -20, -60)
        });
    }

    [TestMethod]
    public void Deve_deixar_vazio_o_valor_antes_do_rateio_quando_o_item_ou_o_lancamento_conta_inteiro()
    {
        var transacao = TransacaoMother.Cria(financas: [-100, -20], lancamentos: [-60, -60]);

        transacao.ApuraFinancas(RegimeApuracaoEnum.Competencia).Should().OnlyContain(x => x.ValorAntesDoRateio == null);
        transacao.ApuraLancamentos(RegimeApuracaoEnum.Caixa).Should().OnlyContain(x => x.ValorAntesDoRateio == null);
    }

    [TestMethod]
    public void Deve_deixar_vazio_o_valor_antes_do_rateio_quando_um_item_so_e_pago_em_parcelas()
    {
        var transacao = TransacaoMother.Cria(financas: [-100], lancamentos: [-50, -50]);

        transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa).Should().OnlyContain(x => x.Valor == -50 && x.ValorAntesDoRateio == null);
    }

    [TestMethod]
    public void Deve_apurar_so_as_contas_quando_a_transacao_nao_tem_financas()
    {
        var transacao = TransacaoMother.Cria(financas: [], lancamentos: [-130, 130]);

        transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa).Should().BeEmpty();
        transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia).Should().BeEmpty();
        transacao.ApuraLancamentos(RegimeApuracaoEnum.Caixa).Should().HaveCount(2).And.OnlyContain(x => x.ValoresPorCategoria.Count == 0);
    }

    [TestMethod]
    public void Deve_apurar_so_a_competencia_quando_a_transacao_nao_tem_lancamentos()
    {
        var transacao = TransacaoMother.Cria(financas: [-130], lancamentos: []);

        transacao.ApuraFinancas(RegimeApuracaoEnum.Competencia).Should().HaveCount(1).And.OnlyContain(x => x.ValoresPorConta.Count == 0);
        transacao.ApuraFinancas(RegimeApuracaoEnum.Caixa).Should().BeEmpty();
        transacao.ApuraLancamentos(RegimeApuracaoEnum.Competencia).Should().BeEmpty();
    }

    private static void AtribuiContas(Transacao transacao, params Conta[] contas)
    {
        foreach (var (lancamento, conta) in transacao.Lancamentos.Zip(contas))
        {
            lancamento.Conta = conta;
        }
    }

    private static void AtribuiCategorias(Transacao transacao, params Categoria[] categorias)
    {
        foreach (var (financa, categoria) in transacao.Financas.Zip(categorias))
        {
            financa.Categoria = categoria;
        }
    }

    private static Conta CriaConta(string nome)
    {
        return new Conta { Nome = nome };
    }

    private static Categoria CriaCategoria(string nome)
    {
        return new Categoria { Nome = nome };
    }

    private static DateOnly Dia(int dia, int mes)
    {
        return new DateOnly(2025, mes, dia);
    }
}
