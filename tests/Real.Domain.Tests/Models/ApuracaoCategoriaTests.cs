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

    // Em 15/02, com previsão de -120,00 para fevereiro.
    private static ApuracaoCategoria ApuraFevereiro(decimal valorConsumido, params decimal[] valoresDasFaturas)
    {
        var fevereiro = new DateOnly(2025, 2, 1);

        var categoria = new Categoria { Id = "padaria", Nome = "Padaria", AplicaDespesa = true };

        return new ApuracaoCategoria
        {
            Competencia = fevereiro,
            Categoria = categoria,
            CategoriaId = categoria.Id,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            Hoje = new DateOnly(2025, 2, 15),
            Financas = valoresDasFaturas.Select(ApuraFatura).ToList(),
            Previsao = new Previsao
            {
                Mes = fevereiro,
                CategoriaId = categoria.Id,
                TipoFinancaId = TipoFinancaEnum.Despesa,
                Valor = -120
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
