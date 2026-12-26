namespace Real.Models;

[TestClass]
public class ConferenciaServiceTests
{
    [TestMethod]
    public void Deve_reunir_so_as_divergencias_com_o_motivo()
    {
        var mercado = TransacaoMother.Cria(financas: [-80], lancamentos: [-80], "Mercado");

        var farmacia = TransacaoMother.Cria(financas: [-50], lancamentos: [-45], "Farmácia");

        var divergencias = new ConferenciaService().ConferirTransacoes([mercado, farmacia]);

        divergencias.Should().Equal(new DivergenciaTransacao
        {
            Transacao = farmacia,
            Motivo = "as finanças somam -50,00 e os lançamentos, -45,00"
        });
    }

    [TestMethod]
    public void Deve_devolver_uma_lista_vazia_quando_todas_fecham()
    {
        var mercado = TransacaoMother.Cria(financas: [-80], lancamentos: [-80]);

        new ConferenciaService().ConferirTransacoes([mercado]).Should().BeEmpty();
    }
}
