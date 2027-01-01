using AwesomeAssertions;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Real;

[TestClass]
public class ExclusaoTransacoesTests
{
    private const string FinancasDoMes = "/Categorias?ModoVisualizacao=Lista&Competencia=" + TestData.Mes;

    private static RealWebSession _web = null!;

    [TestMethod]
    public async Task Deve_excluir_a_transacao_inteira_e_mostrar_o_mes_sem_ela()
    {
        var aba = await AbreTransacaoDaFinanca("Finança fictícia");

        var erros = aba.CollectErrors();

        await aba.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();

        (await aba.InnerTextAsync("main")).Should()
            .Contain("Transação fictícia").And
            .Contain("Finança fictícia").And
            .Contain("Outra finança fictícia");

        await aba.GetByRole(AriaRole.Button, new() { Name = "Excluir" }).ClickAsync();

        await aba.WaitForURLAsync("**/Categorias?Competencia=" + TestData.Mes);

        (await aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should().Contain("Transação excluída com sucesso");

        (await LeFinancasDoMes(aba)).Should()
            .Contain("Mais uma finança fictícia").And
            .NotContain("Finança fictícia").And
            .NotContain("Outra finança fictícia");

        erros.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Deve_voltar_para_os_detalhes_ao_desistir_de_excluir()
    {
        var aba = await AbreTransacaoDaFinanca("Mais uma finança fictícia");

        var detalhes = aba.Url;

        await aba.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();

        await aba.GetByRole(AriaRole.Link, new() { Name = "Cancelar" }).ClickAsync();

        await aba.WaitForURLAsync(detalhes);

        (await LeFinancasDoMes(aba)).Should().Contain("Mais uma finança fictícia");
    }

    private static async Task<IPage> AbreTransacaoDaFinanca(string financa)
    {
        var aba = await _web.OpenPage();

        aba.SetDefaultTimeout(5000);

        await aba.GotoAsync(FinancasDoMes);

        var detalhes = await aba.Locator($"main a:text-is('{financa}')").GetAttributeAsync("href");

        await aba.GotoAsync(detalhes!);

        return aba;
    }

    private static async Task<List<string>> LeFinancasDoMes(IPage aba)
    {
        await aba.GotoAsync(FinancasDoMes);

        return await aba.Locator("main a[href*='/Transacoes/Detalhar']").ReadTexts();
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
