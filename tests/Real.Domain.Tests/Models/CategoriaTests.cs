namespace Real.Models;

[TestClass]
public class CategoriaTests
{
    [TestMethod]
    [DataRow(-100, TipoFinancaEnum.Despesa, DisplayName = "Compra")]
    [DataRow(100, TipoFinancaEnum.Despesa, DisplayName = "Estorno")]
    public void Deve_ser_despesa_quando_a_categoria_so_aceita_despesa(int valor, TipoFinancaEnum esperado)
    {
        var mercado = new Categoria { Nome = "Mercado", AplicaDespesa = true };

        mercado.ObtemTipoFinanca(valor).Should().Be(esperado);
    }

    [TestMethod]
    [DataRow(1000, TipoFinancaEnum.Receita, DisplayName = "Recebimento")]
    [DataRow(-1000, TipoFinancaEnum.Receita, DisplayName = "Devolução")]
    public void Deve_ser_receita_quando_a_categoria_so_aceita_receita(int valor, TipoFinancaEnum esperado)
    {
        var salario = new Categoria { Nome = "Salário", AplicaReceita = true };

        salario.ObtemTipoFinanca(valor).Should().Be(esperado);
    }

    [TestMethod]
    [DataRow(1000, TipoFinancaEnum.Receita, DisplayName = "Dinheiro que entrou")]
    [DataRow(-1000, TipoFinancaEnum.Despesa, DisplayName = "Dinheiro que saiu")]
    public void Deve_seguir_o_sinal_quando_a_categoria_aceita_os_dois(int valor, TipoFinancaEnum esperado)
    {
        var emprestimo = new Categoria { Nome = "Empréstimo", AplicaReceita = true, AplicaDespesa = true };

        emprestimo.ObtemTipoFinanca(valor).Should().Be(esperado);
    }
}
