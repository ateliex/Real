using AwesomeAssertions;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;

namespace Real;

[TestClass]
public class RegistroTransacoesTests
{
    private const string Mes = TestData.Ano + "-11";

    private const string Dia = Mes + "-10";

    private static RealWebSession _web = null!;

    [TestMethod]
    public async Task Deve_registrar_uma_compra_e_mostrar_a_transacao_inteira()
    {
        var aba = await AbrePagina("/");

        var erros = aba.CollectErrors();

        await aba.GetByRole(AriaRole.Link, new() { Name = "Registrar", Exact = true }).ClickAsync();

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        await Registra(aba);

        (await aba.InnerTextAsync("main")).Should().Contain("Compra do mês fictícia").And.Contain("10/11/2030");

        (await LeLinhas(aba, "Finanças")).Should().Equal($"Compra do mês fictícia {TestData.Categoria} Despesa 11/2030 -200,00");

        (await LeLinhas(aba, "Lançamentos")).Should().Equal($"{TestData.Conta} 10/11/2030 -200,00");

        erros.Should().BeEmpty();
    }

    [TestMethod]
    [DataRow("/Categorias")]
    [DataRow("/Contas")]
    public async Task Deve_abrir_a_transacao_pela_apuracao_do_mes(string pagina)
    {
        var descricao = "Compra fictícia vista em " + pagina;

        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, descricao, "-50,00");

        await Registra(aba);

        var detalhes = aba.Url;

        await aba.GotoAsync($"{pagina}?ModoVisualizacao=Lista&Competencia={Mes}");

        await aba.Locator(".accordion-item").Filter(new() { HasText = descricao }).GetByRole(AriaRole.Button).ClickAsync();

        await aba.GetByRole(AriaRole.Link, new() { Name = descricao }).ClickAsync();

        await aba.WaitForURLAsync(detalhes);
    }

    [TestMethod]
    public async Task Deve_registrar_uma_compra_com_duas_financas_em_duas_parcelas()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra no atacado fictícia", "-120,00");

        await Adiciona(aba, "Adicionar finança", "Finança 2");

        await PreencheFinanca(aba, 1, "Comida fictícia", TestData.Categoria, "-80,00");

        await PreencheFinanca(aba, 2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await Adiciona(aba, "Adicionar lançamento", "Lançamento 2");

        await PreencheLancamento(aba, 1, Dia, "-60,00");

        await PreencheLancamento(aba, 2, TestData.Ano + "-12-10", "-60,00");

        await Registra(aba);

        (await LeLinhas(aba, "Finanças")).Should().BeEquivalentTo(
            $"Comida fictícia {TestData.Categoria} Despesa 11/2030 -80,00",
            $"Camiseta fictícia {TestData.OutraCategoria} Despesa 11/2030 -40,00");

        (await LeLinhas(aba, "Lançamentos")).Should().BeEquivalentTo(
            $"{TestData.Conta} 10/11/2030 -60,00",
            $"{TestData.Conta} 10/12/2030 -60,00");
    }

    [TestMethod]
    [DataRow("Adicionar finança", "Finança 2")]
    [DataRow("Adicionar lançamento", "Lançamento 2")]
    public async Task Deve_separar_a_transacao_com_o_que_ja_foi_preenchido(string botao, string grupo)
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        await Adiciona(aba, botao, grupo);

        (await LeCampos(ObtemGrupo(aba, "Transação"))).Should().Equal("Compra do mês fictícia", Dia);

        (await LeCampos(ObtemGrupo(aba, "Finança 1"))).Should().Equal("Compra do mês fictícia", TestData.Categoria, Mes, "-200,00");

        (await LeCampos(ObtemGrupo(aba, "Lançamento 1"))).Should().Equal(TestData.Conta, Dia, "-200,00");
    }

    [TestMethod]
    public async Task Deve_voltar_aos_seis_campos_ao_tirar_a_financa_adicionada_por_engano()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        var preenchido = await LeCampos(aba.Locator("main"));

        preenchido.Should().HaveCount(6);

        await Adiciona(aba, "Adicionar finança", "Finança 2");

        await RemoveFinanca(aba, 2);

        (await LeCampos(aba.Locator("main"))).Should().Equal(preenchido);
    }

    [TestMethod]
    public async Task Deve_continuar_separada_ao_tirar_a_financa_se_as_partes_ficaram_diferentes()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        await Adiciona(aba, "Adicionar finança", "Finança 2");

        await PreencheFinanca(aba, 1, "Comida fictícia", TestData.OutraCategoria, "-210,00");

        await RemoveFinanca(aba, 2);

        (await LeCampos(ObtemGrupo(aba, "Finança 1"))).Should().Equal("Comida fictícia", TestData.OutraCategoria, Mes, "-210,00");

        (await LeCampos(ObtemGrupo(aba, "Lançamento 1"))).Should().Equal(TestData.Conta, Dia, "-200,00");
    }

    [TestMethod]
    public async Task Deve_manter_a_segunda_financa_ao_tirar_a_primeira()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        await Adiciona(aba, "Adicionar finança", "Finança 2");

        await PreencheFinanca(aba, 2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await ObtemGrupo(aba, "Finança 1").GetByRole(AriaRole.Button, new() { Name = "Remover" }).ClickAsync();

        await Assertions.Expect(ObtemGrupo(aba, "Finança 2")).ToHaveCountAsync(0);

        (await LeCampos(ObtemGrupo(aba, "Finança 1"))).Should().Equal("Camiseta fictícia", TestData.OutraCategoria, Mes, "-40,00");
    }

    [TestMethod]
    public async Task Deve_mostrar_o_motivo_da_recusa_e_manter_os_seis_campos()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,005");

        await RegistraERecusa(aba, "o valor -200,005 tem mais de duas casas decimais");
    }

    [TestMethod]
    public async Task Deve_mostrar_o_motivo_da_recusa_e_manter_as_partes_separadas()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra no atacado fictícia", "-200,00");

        await Adiciona(aba, "Adicionar finança", "Finança 2");

        await PreencheFinanca(aba, 2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await RegistraERecusa(aba, "as finanças somam -240,00 e os lançamentos, -200,00");
    }

    [TestMethod]
    public async Task Deve_pedir_a_categoria_antes_de_registrar()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        var categoria = ObtemGrupo(aba, "Transação").GetByLabel("Categoria");

        await categoria.SelectOptionAsync("");

        await ClicaEmRegistrar(aba);

        (await categoria.EvaluateAsync<bool>("x => x.validity.valueMissing")).Should().BeTrue();

        aba.Url.Should().EndWith("/Transacoes/Criar");
    }

    [TestMethod]
    public async Task Deve_pedir_a_virgula_antes_dos_centavos()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200.50");

        await ClicaEmRegistrar(aba);

        var valor = ObtemGrupo(aba, "Transação").GetByLabel("Valor");

        (await valor.EvaluateAsync<bool>("x => x.validity.patternMismatch")).Should().BeTrue();

        aba.Url.Should().EndWith("/Transacoes/Criar");
    }

    [TestMethod]
    public async Task Deve_registrar_com_a_tecla_Enter()
    {
        var aba = await AbrePagina("/Transacoes/Criar");

        await PreencheTransacaoSimples(aba, "Compra do mês fictícia", "-200,00");

        await ObtemGrupo(aba, "Transação").GetByLabel("Valor").PressAsync("Enter");

        await aba.WaitForURLAsync(new Regex("/Transacoes/Detalhar"));
    }

    private static async Task<IPage> AbrePagina(string pagina)
    {
        var aba = await _web.OpenPage();

        aba.SetDefaultTimeout(5000);

        var resposta = await aba.GotoAsync(pagina);

        resposta!.Status.Should().Be(200, "a página {0} precisa existir", pagina);

        return aba;
    }

    // Uma finança e um lançamento, com a mesma descrição, a mesma data e o mesmo valor.
    private static async Task PreencheTransacaoSimples(IPage aba, string descricao, string valor)
    {
        var transacao = ObtemGrupo(aba, "Transação");

        await transacao.GetByLabel("Descrição").FillAsync(descricao);

        await transacao.GetByLabel("Data").FillAsync(Dia);

        await transacao.GetByLabel("Categoria").SelectOptionAsync(new SelectOptionValue { Label = TestData.Categoria });

        await transacao.GetByLabel("Competência").FillAsync(Mes);

        await transacao.GetByLabel("Conta").SelectOptionAsync(new SelectOptionValue { Label = TestData.Conta });

        await transacao.GetByLabel("Valor").FillAsync(valor);
    }

    private static async Task PreencheFinanca(IPage aba, int numero, string descricao, string categoria, string valor)
    {
        var financa = ObtemGrupo(aba, $"Finança {numero}");

        await financa.GetByLabel("Descrição").FillAsync(descricao);

        await financa.GetByLabel("Categoria").SelectOptionAsync(new SelectOptionValue { Label = categoria });

        await financa.GetByLabel("Competência").FillAsync(Mes);

        await financa.GetByLabel("Valor").FillAsync(valor);
    }

    private static async Task PreencheLancamento(IPage aba, int numero, string dia, string valor)
    {
        var lancamento = ObtemGrupo(aba, $"Lançamento {numero}");

        await lancamento.GetByLabel("Conta").SelectOptionAsync(new SelectOptionValue { Label = TestData.Conta });

        await lancamento.GetByLabel("Data").FillAsync(dia);

        await lancamento.GetByLabel("Valor").FillAsync(valor);
    }

    private static async Task Adiciona(IPage aba, string botao, string grupo)
    {
        await aba.GetByRole(AriaRole.Button, new() { Name = botao }).ClickAsync();

        await ObtemGrupo(aba, grupo).WaitForAsync();
    }

    private static async Task RemoveFinanca(IPage aba, int numero)
    {
        var financa = ObtemGrupo(aba, $"Finança {numero}");

        await financa.GetByRole(AriaRole.Button, new() { Name = "Remover" }).ClickAsync();

        await Assertions.Expect(financa).ToHaveCountAsync(0);
    }

    private static async Task Registra(IPage aba)
    {
        await ClicaEmRegistrar(aba);

        await aba.WaitForURLAsync(new Regex("/Transacoes/Detalhar"));
    }

    private static async Task RegistraERecusa(IPage aba, string motivo)
    {
        var preenchido = await LeCampos(aba.Locator("main"));

        await ClicaEmRegistrar(aba);

        (await aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should().Contain(motivo);

        (await LeCampos(aba.Locator("main"))).Should().Equal(preenchido);
    }

    private static Task ClicaEmRegistrar(IPage aba)
    {
        return aba.GetByRole(AriaRole.Button, new() { Name = "Registrar", Exact = true }).ClickAsync();
    }

    private static ILocator ObtemGrupo(IPage aba, string nome)
    {
        return aba.GetByRole(AriaRole.Group, new() { Name = nome, Exact = true });
    }

    private static Task<string[]> LeCampos(ILocator parte)
    {
        return parte
            .Locator("input:not([type=hidden]), select")
            .EvaluateAllAsync<string[]>("campos => campos.map(x => x.selectedOptions ? x.selectedOptions[0].text : x.value)");
    }

    private static Task<List<string>> LeLinhas(IPage aba, string tabela)
    {
        return aba.GetByRole(AriaRole.Table, new() { Name = tabela }).Locator("tbody tr").ReadTexts();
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
