namespace Real.Models;

[TestClass]
public class PrevisaoTests
{
    [TestMethod]
    [DataRow("2025-01-15", 0, -1000, 0, DisplayName = "Mês que ainda não começou")]
    [DataRow("2025-02-15", 0, -1000, 0, DisplayName = "Antes da primeira compra")]
    [DataRow("2025-02-15", -200, -800, 0, DisplayName = "Dentro do previsto")]
    [DataRow("2025-02-28", -200, -800, 0, DisplayName = "Último dia do mês")]
    [DataRow("2025-02-15", -1000, 0, 0, DisplayName = "Gasto igual ao previsto")]
    [DataRow("2025-02-15", -1200, 0, 200, DisplayName = "Estourou")]
    [DataRow("2025-02-15", 50, -1050, 0, DisplayName = "Estorno maior que os gastos")]
    [DataRow("2025-03-01", -200, 0, -800, DisplayName = "Mês encerrado com sobra")]
    [DataRow("2025-03-01", -1200, 0, 200, DisplayName = "Mês encerrado, estourou")]
    [DataRow("2025-03-01", 50, 0, -1050, DisplayName = "Mês encerrado, estorno maior que os gastos")]
    [DataRow("2026-01-15", -200, 0, -800, DisplayName = "Ano seguinte")]
    public void Deve_calcular_o_restante_e_o_excedente_de_uma_despesa_de_1000_em_fevereiro(string hoje, int valorConsumido, int restante, int excedente)
    {
        var previsao = CriaPrevisao(TipoFinancaEnum.Despesa, -1000);

        CalculaRestanteEExcedente(previsao, valorConsumido, hoje).Should().Be(((decimal)restante, (decimal)excedente));
    }

    [TestMethod]
    [DataRow("2025-02-15", 700, 300, 0, DisplayName = "Dentro do previsto")]
    [DataRow("2025-02-15", 1200, 0, 200, DisplayName = "Superou")]
    [DataRow("2025-03-01", 700, 0, -300, DisplayName = "Mês encerrado, abaixo do previsto")]
    [DataRow("2025-03-01", 1200, 0, 200, DisplayName = "Mês encerrado, superou")]
    public void Deve_calcular_o_restante_e_o_excedente_de_uma_receita_de_1000_em_fevereiro(string hoje, int valorConsumido, int restante, int excedente)
    {
        var previsao = CriaPrevisao(TipoFinancaEnum.Receita, 1000);

        CalculaRestanteEExcedente(previsao, valorConsumido, hoje).Should().Be(((decimal)restante, (decimal)excedente));
    }

    [TestMethod]
    public void Deve_guardar_o_mes_no_dia_1()
    {
        var previsao = CriaPrevisao(TipoFinancaEnum.Despesa, -1000);

        previsao.Mes = new DateOnly(2025, 2, 15);

        previsao.Mes.Should().Be(new DateOnly(2025, 2, 1));
    }

    private static Previsao CriaPrevisao(TipoFinancaEnum tipoFinancaId, decimal valor)
    {
        return new Previsao
        {
            Mes = new DateOnly(2025, 2, 1),
            Valor = valor,
            TipoFinancaId = tipoFinancaId,
            CategoriaId = "categoria"
        };
    }

    private static (decimal Restante, decimal Excedente) CalculaRestanteEExcedente(Previsao previsao, decimal valorConsumido, string hoje)
    {
        var data = DateOnly.ParseExact(hoje, "yyyy-MM-dd");

        return (previsao.CalculaRestante(valorConsumido, data), previsao.CalculaExcedente(valorConsumido, data));
    }
}
