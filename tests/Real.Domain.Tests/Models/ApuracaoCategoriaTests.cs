namespace Real.Models;

[TestClass]
public class ApuracaoCategoriaTests
{
    [TestMethod]
    public void Deve_restar_so_o_que_falta_comprar_quando_a_fatura_vence_no_mes_seguinte()
    {
        var apuracao = ApuraFevereiro(valorConsumido: -100);

        apuracao.ValorRestante.Should().Be(-20);
        apuracao.Valor.Should().Be(-20);
    }

    [TestMethod]
    public void Deve_restar_a_previsao_inteira_quando_a_fatura_e_de_compra_do_mes_anterior()
    {
        var apuracao = ApuraFevereiro(valorConsumido: 0, valoresDasFaturas: -100);

        apuracao.ValorRestante.Should().Be(-120);
        apuracao.Valor.Should().Be(-220);
    }

    [TestMethod]
    public void Deve_mostrar_o_excedente_quando_as_compras_do_mes_passam_do_previsto()
    {
        var apuracao = ApuraFevereiro(valorConsumido: -150);

        apuracao.ValorExcedente.Should().Be(30);
        apuracao.ValorRestante.Should().Be(0);
    }

    [TestMethod]
    [DataRow(TipoFinancaEnum.Despesa, -120, -120, true, DisplayName = "Gastou o previsto")]
    [DataRow(TipoFinancaEnum.Despesa, -120, -90, true, DisplayName = "Gastou menos")]
    [DataRow(TipoFinancaEnum.Despesa, -120, -150, false, DisplayName = "Gastou mais")]
    [DataRow(TipoFinancaEnum.Receita, 1000, 1000, true, DisplayName = "Recebeu o previsto")]
    [DataRow(TipoFinancaEnum.Receita, 1000, 1200, true, DisplayName = "Recebeu mais")]
    [DataRow(TipoFinancaEnum.Receita, 1000, 700, false, DisplayName = "Recebeu menos")]
    public void Deve_dizer_se_o_mes_encerrado_ficou_dentro_do_previsto(TipoFinancaEnum tipo, int valorPrevisto, int valorConsumido, bool esperado)
    {
        var apuracao = Apura(new DateOnly(2025, 3, 15), tipo, valorPrevisto, valorConsumido);

        apuracao.EstaDentroPrevisto.Should().Be(esperado);
    }

    // Em 15/02, com previsão de -120,00.
    private static ApuracaoCategoria ApuraFevereiro(decimal valorConsumido, params decimal[] valoresDasFaturas)
    {
        return Apura(new DateOnly(2025, 2, 15), TipoFinancaEnum.Despesa, valorPrevisto: -120, valorConsumido, valoresDasFaturas);
    }

    // O mês apurado é sempre fevereiro.
    private static ApuracaoCategoria Apura(
        DateOnly hoje,
        TipoFinancaEnum tipo,
        decimal valorPrevisto,
        decimal valorConsumido,
        params decimal[] valoresDasFaturas)
    {
        var fevereiro = new DateOnly(2025, 2, 1);

        var categoria = new Categoria { Id = "padaria", Nome = "Padaria", AplicaReceita = true, AplicaDespesa = true };

        return new ApuracaoCategoria
        {
            Competencia = fevereiro,
            Categoria = categoria,
            CategoriaId = categoria.Id,
            TipoFinancaId = tipo,
            Hoje = hoje,
            Financas = valoresDasFaturas.Select(ApuraFatura).ToList(),
            Previsao = new Previsao
            {
                Mes = fevereiro,
                CategoriaId = categoria.Id,
                TipoFinancaId = tipo,
                Valor = valorPrevisto
            },
            ValorConsumido = valorConsumido
        };
    }

    private static ApuracaoFinanca ApuraFatura(decimal valor)
    {
        return new ApuracaoFinanca
        {
            Financa = TransacaoMother.Cria([valor], [valor]).Financas.Single(),
            ValoresPorConta = [],
            Mes = new DateOnly(2025, 2, 1),
            Data = new DateOnly(2025, 2, 10),
            Valor = valor
        };
    }
}
