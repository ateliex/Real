using AwesomeAssertions;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Real;

[TestClass]
public class ApuracoesTests
{
    private static RealWebFactory _web = null!;

    private static Uri _endereco = null!;

    private static IPlaywright _playwright = null!;

    private static IBrowser _browser = null!;

    [TestMethod]
    [DataRow("/?Ano=" + TestData.Ano, TestData.Categoria, DisplayName = "Por categoria, no ano")]
    [DataRow("/Categorias?Competencia=" + TestData.Mes, TestData.Categoria, DisplayName = "Por categoria, no mês")]
    [DataRow("/Contas?Competencia=" + TestData.Mes, TestData.Conta, DisplayName = "Por conta, no mês")]
    public async Task Pagina_de_apuracao_abre_sem_erros(string pagina, string textoEsperado)
    {
        var aba = await _browser.NewPageAsync();

        var erros = ColetaErros(aba);

        await aba.GotoAsync(new Uri(_endereco, pagina).ToString(), new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

        erros.Should().BeEmpty();

        var conteudo = await aba.InnerTextAsync("main");

        await aba.CloseAsync();

        conteudo.Should().Contain(textoEsperado);
    }

    private static List<string> ColetaErros(IPage aba)
    {
        var erros = new List<string>();

        aba.PageError += (_, erro) => erros.Add($"JavaScript: {erro}");

        aba.Console += (_, mensagem) =>
        {
            if (mensagem.Type == "error")
            {
                erros.Add($"Console: {mensagem.Text}");
            }
        };

        aba.Response += (_, resposta) =>
        {
            if (resposta.Status >= 400)
            {
                erros.Add($"HTTP {resposta.Status}: {resposta.Url}");
            }
        };

        return erros;
    }

    [ClassInitialize]
    public static async Task Abre(TestContext context)
    {
        _web = new RealWebFactory();

        _endereco = _web.Start();

        _playwright = await Playwright.CreateAsync();

        // Usa o Edge instalado no Windows, sem baixar os navegadores do Playwright.
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge" });
    }

    [ClassCleanup]
    public static async Task Fecha()
    {
        await _browser.CloseAsync();

        _playwright.Dispose();

        await _web.DisposeAsync();
    }
}
