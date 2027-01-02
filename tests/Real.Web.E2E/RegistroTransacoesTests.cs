using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace Real;

[TestClass]
public class RegistroTransacoesTests
{
    private static RealWebSession _web = null!;

    [TestMethod]
    public async Task Deve_registrar_uma_compra_e_mostrar_a_transacao_inteira()
    {
        var pagina = await TransacaoPage.Abre(_web, "/");

        var erros = pagina.Aba.CollectErrors();

        await pagina.Aba.GetByRole(AriaRole.Link, new() { Name = "Registrar", Exact = true }).ClickAsync();

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        await pagina.Registra();

        (await pagina.Aba.InnerTextAsync("main")).Should().Contain("Compra do mês fictícia").And.Contain("10/11/2030");

        (await pagina.LeLinhas("Finanças")).Should().Equal($"Compra do mês fictícia {TestData.Categoria} Despesa 11/2030 -200,00");

        (await pagina.LeLinhas("Lançamentos")).Should().Equal($"{TestData.Conta} 10/11/2030 -200,00");

        erros.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow("/Categorias")]
    [DataRow("/Contas")]
    public async Task Deve_abrir_a_transacao_pela_apuracao_do_mes(string apuracao)
    {
        var descricao = "Compra fictícia vista em " + apuracao;

        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples(descricao, "-50,00");

        await pagina.Registra();

        var detalhes = pagina.Aba.Url;

        await pagina.Aba.GotoAsync($"{apuracao}?ModoVisualizacao=Lista&Competencia={TestData.MesRegistrado}");

        await pagina.Aba.Locator(".accordion-item").Filter(new() { HasText = descricao }).GetByRole(AriaRole.Button).ClickAsync();

        await pagina.Aba.GetByRole(AriaRole.Link, new() { Name = descricao }).ClickAsync();

        await pagina.Aba.WaitForURLAsync(detalhes);
    }

    [TestMethod]
    public async Task Deve_registrar_uma_compra_com_duas_financas_em_duas_parcelas()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra no atacado fictícia", "-120,00");

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.PreencheFinanca(1, "Comida fictícia", TestData.Categoria, "-80,00");

        await pagina.PreencheFinanca(2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await pagina.Adiciona("Adicionar lançamento", "Lançamento 2");

        await pagina.PreencheLancamento(1, TestData.DiaRegistrado, "-60,00");

        await pagina.PreencheLancamento(2, TestData.Ano + "-12-10", "-60,00");

        await pagina.Registra();

        (await pagina.LeLinhas("Finanças")).Should().BeEquivalentTo(
            $"Comida fictícia {TestData.Categoria} Despesa 11/2030 -80,00",
            $"Camiseta fictícia {TestData.OutraCategoria} Despesa 11/2030 -40,00");

        (await pagina.LeLinhas("Lançamentos")).Should().BeEquivalentTo(
            $"{TestData.Conta} 10/11/2030 -60,00",
            $"{TestData.Conta} 10/12/2030 -60,00");
    }

    [TestMethod]
    [DataRow("Adicionar finança", "Finança 2")]
    [DataRow("Adicionar lançamento", "Lançamento 2")]
    public async Task Deve_separar_a_transacao_com_o_que_ja_foi_preenchido(string botao, string grupo)
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        await pagina.Adiciona(botao, grupo);

        (await pagina.LeCampos("Transação")).Should().Equal("Compra do mês fictícia", TestData.DiaRegistrado);

        (await pagina.LeCampos("Finança 1")).Should().Equal("Compra do mês fictícia", TestData.Categoria, TestData.MesRegistrado, "-200,00");

        (await pagina.LeCampos("Lançamento 1")).Should().Equal(TestData.Conta, TestData.DiaRegistrado, "-200,00");
    }

    [TestMethod]
    public async Task Deve_voltar_aos_seis_campos_ao_tirar_a_financa_adicionada_por_engano()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        var preenchido = await pagina.LeCampos();

        preenchido.Should().HaveCount(6);

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.RemoveFinanca(2);

        (await pagina.LeCampos()).Should().Equal(preenchido);
    }

    [TestMethod]
    public async Task Deve_continuar_separada_ao_tirar_a_financa_se_as_partes_ficaram_diferentes()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.PreencheFinanca(1, "Comida fictícia", TestData.OutraCategoria, "-210,00");

        await pagina.RemoveFinanca(2);

        (await pagina.LeCampos("Finança 1")).Should().Equal("Comida fictícia", TestData.OutraCategoria, TestData.MesRegistrado, "-210,00");

        (await pagina.LeCampos("Lançamento 1")).Should().Equal(TestData.Conta, TestData.DiaRegistrado, "-200,00");
    }

    [TestMethod]
    public async Task Deve_manter_a_segunda_financa_ao_tirar_a_primeira()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.PreencheFinanca(2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await pagina.ObtemGrupo("Finança 1").GetByRole(AriaRole.Button, new() { Name = "Remover" }).ClickAsync();

        await Assertions.Expect(pagina.ObtemGrupo("Finança 2")).ToHaveCountAsync(0);

        (await pagina.LeCampos("Finança 1")).Should().Equal("Camiseta fictícia", TestData.OutraCategoria, TestData.MesRegistrado, "-40,00");
    }

    [TestMethod]
    public async Task Deve_mostrar_o_motivo_da_recusa_e_manter_os_seis_campos()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,005");

        await RegistraERecusa(pagina, "o valor -200,005 tem mais de duas casas decimais");
    }

    [TestMethod]
    public async Task Deve_mostrar_o_motivo_da_recusa_e_manter_as_partes_separadas()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra no atacado fictícia", "-200,00");

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.PreencheFinanca(2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await RegistraERecusa(pagina, "as finanças somam -240,00 e os lançamentos, -200,00");
    }

    [TestMethod]
    public async Task Deve_pedir_a_categoria_antes_de_registrar()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        var categoria = pagina.ObtemGrupo("Transação").GetByLabel("Categoria");

        await categoria.SelectOptionAsync("");

        await pagina.ClicaEmRegistrar();

        (await categoria.EvaluateAsync<bool>("x => x.validity.valueMissing")).Should().BeTrue();

        pagina.Aba.Url.Should().EndWith("/Transacoes/Criar");
    }

    [TestMethod]
    public async Task Deve_pedir_a_virgula_antes_dos_centavos()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200.50");

        await pagina.ClicaEmRegistrar();

        var valor = pagina.ObtemGrupo("Transação").GetByLabel("Valor");

        (await valor.EvaluateAsync<bool>("x => x.validity.patternMismatch")).Should().BeTrue();

        pagina.Aba.Url.Should().EndWith("/Transacoes/Criar");
    }

    [TestMethod]
    public async Task Deve_registrar_com_a_tecla_Enter()
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", "-200,00");

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").PressAsync("Enter");

        await pagina.Aba.WaitForURLAsync(new Regex("/Transacoes/Detalhar"));
    }

    private static async Task RegistraERecusa(TransacaoPage pagina, string motivo)
    {
        var preenchido = await pagina.LeCampos();

        await pagina.ClicaEmRegistrar();

        (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should().Contain(motivo);

        (await pagina.LeCampos()).Should().Equal(preenchido);
    }

    [ClassInitialize]
    public static async Task Abre(TestContext context)
    {
        _web = await RealWebSession.Start();
    }

    [ClassCleanup]
    public static async Task Fecha()
    {
        await _web.DisposeAsync();
    }
}
