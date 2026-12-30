using AwesomeAssertions;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Real;

[TestClass]
public class ApuracoesTests
{
    private static RealWebSession _web = null!;

    [TestMethod]
    [DataRow("/?Ano=" + TestData.Ano, TestData.Categoria, DisplayName = "Por categoria, no ano")]
    [DataRow("/Categorias?Competencia=" + TestData.Mes, TestData.Categoria, DisplayName = "Por categoria, no mês")]
    [DataRow("/Contas?Competencia=" + TestData.Mes, TestData.Conta, DisplayName = "Por conta, no mês")]
    [DataRow("/Categorias?ModoVisualizacao=Lista&RegimeApuracao=Caixa&Competencia=" + TestData.Mes, TestData.Categoria, DisplayName = "Por categoria, no mês, em lista")]
    [DataRow("/Contas?ModoVisualizacao=Lista&Competencia=" + TestData.Mes, TestData.Conta, DisplayName = "Por conta, no mês, em lista")]
    [DataRow("/Contas?Competencia=" + TestData.Mes, "Sem Conta", DisplayName = "Por conta, com o que resta das previsões")]
    public async Task Deve_abrir_as_paginas_de_apuracao_sem_erros(string pagina, string textoEsperado)
    {
        var aba = await _web.OpenPage();

        var erros = aba.CollectErrors();

        await aba.GotoAsync(pagina, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

        erros.Should().BeEmpty();

        var conteudo = await aba.InnerTextAsync("main");

        await aba.CloseAsync();

        conteudo.Should().Contain(textoEsperado);
    }

    [TestMethod]
    public async Task Deve_mostrar_uma_sublinha_para_cada_categoria_do_lancamento()
    {
        var sublinhas = await ObtemSublinhas("/Contas?ModoVisualizacao=Lista&RegimeApuracao=Caixa&Competencia=" + TestData.Mes);

        sublinhas.Should().BeEquivalentTo(
            $"01/{TestData.Ano} {TestData.Categoria} -50,01",
            $"01/{TestData.Ano} {TestData.OutraCategoria} -11,72");
    }

    [TestMethod]
    public async Task Deve_mostrar_uma_sublinha_para_cada_conta_da_financa()
    {
        var sublinhas = await ObtemSublinhas("/Categorias?ModoVisualizacao=Lista&RegimeApuracao=Competencia&Competencia=" + TestData.Mes);

        sublinhas.Should().BeEquivalentTo(
            $"{TestData.Conta} -50,01",
            $"{TestData.OutraConta} -49,99",
            $"{TestData.OutraConta} -11,73",
            $"{TestData.Conta} -11,72");
    }

    [TestMethod]
    public async Task Deve_mostrar_em_caixa_so_a_conta_de_cada_pagamento()
    {
        var aba = await _web.OpenPage();

        await aba.GotoAsync("/Categorias?ModoVisualizacao=Lista&RegimeApuracao=Caixa&Competencia=" + TestData.Mes);

        var conteudo = await aba.TextContentAsync("main");

        await aba.CloseAsync();

        conteudo.Should().Contain(TestData.Conta).And.NotContain(TestData.OutraConta);
    }

    [TestMethod]
    public async Task Deve_mostrar_em_caixa_a_categoria_que_estourou_antes_de_ser_paga()
    {
        var aba = await _web.OpenPage();

        await aba.GotoAsync("/Categorias?ModoVisualizacao=Lista&RegimeApuracao=Caixa&Competencia=" + TestData.Mes);

        var conteudo = await aba.TextContentAsync("main");

        await aba.CloseAsync();

        conteudo.Should().Contain(TestData.CategoriaEstourada).And.Contain("(+30,00)");
    }

    [TestMethod]
    [DataRow("Competencia")]
    [DataRow("Caixa")]
    public async Task Deve_destacar_a_categoria_que_passou_do_previsto(string regime)
    {
        var destaques = await ObtemTextos($"/Categorias?ModoVisualizacao=Lista&RegimeApuracao={regime}&Competencia={TestData.Mes}", "tr.Previsao .text-danger");

        destaques.Should().Equal("(+30,00)");
    }

    [TestMethod]
    [DataRow("/Categorias", "Caixa", "-80,00")]
    [DataRow("/Contas", "Competencia", "-60,00")]
    public async Task Deve_mostrar_o_valor_inteiro_do_que_foi_rateado(string pagina, string regime, string valorInteiro)
    {
        var selos = await ObtemSelos($"{pagina}?ModoVisualizacao=Lista&RegimeApuracao={regime}&Competencia={TestData.MesRateado}");

        selos.Should().Contain("rateado de " + valorInteiro);
    }

    [TestMethod]
    [DataRow("/Categorias")]
    [DataRow("/Contas")]
    public async Task Deve_marcar_a_transacao_recorrente(string pagina)
    {
        var marcas = await ObtemTextos($"{pagina}?ModoVisualizacao=Lista&RegimeApuracao=Competencia&Competencia={TestData.MesRateado}", "tbody .bi-arrow-repeat");

        marcas.Should().NotBeEmpty();
    }

    [TestMethod]
    [DataRow("Competencia")]
    [DataRow("Caixa")]
    public async Task Deve_mostrar_no_ano_a_categoria_que_teve_a_compra_estornada_em_outro_mes(string regime)
    {
        var linhas = await ObtemTextos($"/?Ano={TestData.Ano}&RegimeApuracao={regime}", "tbody tr");

        linhas.Should().Contain($"{TestData.CategoriaEstornada} 0,00 0,00 0,00 0,00 -80,00 80,00 0,00 0,00 0,00 0,00 0,00 0,00 0,00");
    }

    [TestMethod]
    [DataRow("/Categorias")]
    [DataRow("/Contas")]
    public async Task Deve_mostrar_em_caixa_o_mes_de_competencia_de_cada_financa(string pagina)
    {
        var selos = await ObtemSelos($"{pagina}?ModoVisualizacao=Lista&RegimeApuracao=Caixa&Competencia={TestData.Ano}-02");

        selos.Where(x => x == "01/" + TestData.Ano).Should().HaveCount(3);
    }

    [TestMethod]
    [DataRow("/Categorias")]
    [DataRow("/Contas")]
    public async Task Deve_omitir_em_competencia_o_mes_que_ja_e_o_da_pagina(string pagina)
    {
        var selos = await ObtemSelos($"{pagina}?ModoVisualizacao=Lista&RegimeApuracao=Competencia&Competencia={TestData.Mes}");

        selos.Should().NotBeEmpty().And.NotContain("01/" + TestData.Ano);
    }

    [TestMethod]
    public async Task Deve_mostrar_por_conta_o_dia_de_cada_lancamento_em_competencia()
    {
        var aba = await _web.OpenPage();

        await aba.GotoAsync("/Contas?ModoVisualizacao=Lista&RegimeApuracao=Competencia&Competencia=" + TestData.Mes);

        var conta = aba.Locator(".accordion-item").Filter(new LocatorFilterOptions { HasText = TestData.OutraConta });

        var dias = await conta.Locator("tbody tr:not(.Sublinha) td:first-child").AllTextContentsAsync();

        await aba.CloseAsync();

        dias.Should().Equal("05/fev.", "10/fev.");
    }

    [TestMethod]
    [DataRow("Tabela")]
    [DataRow("Lista")]
    public async Task Deve_mostrar_na_linha_da_conta_quanto_foi_pago(string modo)
    {
        var selos = await ObtemTextos($"/Contas?ModoVisualizacao={modo}&RegimeApuracao=Caixa&Competencia={TestData.MesPago}", ".Pagamento");

        selos.Should().BeEquivalentTo("recebido 900,00", "pago 180,00", "pago 100,00 de 180,00");
    }

    [TestMethod]
    [DataRow("Tabela")]
    [DataRow("Lista")]
    public async Task Deve_mostrar_como_previsto_o_pagamento_com_data_futura(string modo)
    {
        var selos = await ObtemTextos($"/Contas?ModoVisualizacao={modo}&RegimeApuracao=Caixa&Competencia={TestData.MesAPagar}", ".Pagamento");

        selos.Should().BeEquivalentTo("recebimento previsto 900,00", "pagamento previsto 180,00");
    }

    private static Task<List<string>> ObtemSublinhas(string pagina)
    {
        return ObtemTextos(pagina, "tr.Sublinha");
    }

    private static Task<List<string>> ObtemSelos(string pagina)
    {
        return ObtemTextos(pagina, "tbody .badge");
    }

    private static async Task<List<string>> ObtemTextos(string pagina, string seletor)
    {
        var aba = await _web.OpenPage();

        await aba.GotoAsync(pagina);

        var textos = await aba.Locator(seletor).ReadTexts();

        await aba.CloseAsync();

        return textos;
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
