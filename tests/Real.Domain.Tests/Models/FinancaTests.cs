namespace Real.Models;

[TestClass]
public class FinancaTests
{
    [TestMethod]
    public void Deve_guardar_a_competencia_no_dia_1()
    {
        var financa = new Financa
        {
            Descricao = "Comida",
            Competencia = new DateOnly(2025, 2, 15),
            Valor = -80,
            TipoFinancaId = TipoFinancaEnum.Despesa,
            CategoriaId = "mercado"
        };

        financa.Competencia.Should().Be(new DateOnly(2025, 2, 1));
    }
}
