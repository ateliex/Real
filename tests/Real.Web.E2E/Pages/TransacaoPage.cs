using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace Real.Pages;

/// <summary>
/// As páginas de registrar, corrigir, excluir e ver uma transação, usadas como o usuário as usa.
/// </summary>
public class TransacaoPage
{
    public IPage Aba { get; }

    private TransacaoPage(IPage aba)
    {
        Aba = aba;
    }

    public static async Task<TransacaoPage> Abre(RealWebSession web, string endereco)
    {
        var aba = await web.OpenPage();

        aba.SetDefaultTimeout(5000);

        var resposta = await aba.GotoAsync(endereco);

        resposta!.Status.Should().Be(200, "a página {0} precisa existir", endereco);

        return new TransacaoPage(aba);
    }

    // Uma finança e um lançamento, com a mesma descrição, a mesma data e o mesmo valor.
    public async Task PreencheTransacaoSimples(string descricao, string valor)
    {
        var transacao = ObtemGrupo("Transação");

        await transacao.GetByLabel("Descrição").FillAsync(descricao);

        await transacao.GetByLabel("Data").FillAsync(TestData.DiaRegistrado);

        await transacao.GetByLabel("Categoria").SelectOptionAsync(new SelectOptionValue { Label = TestData.Categoria });

        await transacao.GetByLabel("Competência").FillAsync(TestData.MesRegistrado);

        await transacao.GetByLabel("Conta").SelectOptionAsync(new SelectOptionValue { Label = TestData.Conta });

        await transacao.GetByLabel("Valor").FillAsync(valor);
    }

    public async Task PreencheFinanca(int numero, string descricao, string categoria, string valor)
    {
        var financa = ObtemGrupo($"Finança {numero}");

        await financa.GetByLabel("Descrição").FillAsync(descricao);

        await financa.GetByLabel("Categoria").SelectOptionAsync(new SelectOptionValue { Label = categoria });

        await financa.GetByLabel("Competência").FillAsync(TestData.MesRegistrado);

        await financa.GetByLabel("Valor").FillAsync(valor);
    }

    public async Task PreencheLancamento(int numero, string dia, string valor)
    {
        var lancamento = ObtemGrupo($"Lançamento {numero}");

        await lancamento.GetByLabel("Conta").SelectOptionAsync(new SelectOptionValue { Label = TestData.Conta });

        await lancamento.GetByLabel("Data").FillAsync(dia);

        await lancamento.GetByLabel("Valor").FillAsync(valor);
    }

    public async Task Adiciona(string botao, string grupo)
    {
        await Aba.GetByRole(AriaRole.Button, new() { Name = botao }).ClickAsync();

        await ObtemGrupo(grupo).WaitForAsync();
    }

    public async Task RemoveFinanca(int numero)
    {
        var financa = ObtemGrupo($"Finança {numero}");

        await financa.GetByRole(AriaRole.Button, new() { Name = "Remover" }).ClickAsync();

        await Assertions.Expect(financa).ToHaveCountAsync(0);
    }

    public async Task Registra()
    {
        await ClicaEmRegistrar();

        await Aba.WaitForURLAsync(new Regex("/Transacoes/Detalhar"));
    }

    public Task ClicaEmRegistrar()
    {
        return Aba.GetByRole(AriaRole.Button, new() { Name = "Registrar", Exact = true }).ClickAsync();
    }

    public async Task AbreCorrecao()
    {
        await Aba.GetByRole(AriaRole.Link, new() { Name = "Corrigir" }).ClickAsync();

        await Aba.WaitForURLAsync(new Regex("/Transacoes/Editar"));
    }

    public async Task Corrige()
    {
        await ClicaEmCorrigir();

        await Aba.WaitForURLAsync(new Regex("/Transacoes/Detalhar"));
    }

    public Task ClicaEmCorrigir()
    {
        return Aba.GetByRole(AriaRole.Button, new() { Name = "Corrigir", Exact = true }).ClickAsync();
    }

    public async Task Exclui()
    {
        await AbreExclusao();

        await ClicaEmExcluir();

        await Aba.WaitForURLAsync(new Regex("/Categorias"));
    }

    public async Task AbreExclusao()
    {
        await Aba.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();

        await Aba.WaitForURLAsync(new Regex("/Transacoes/Excluir"));
    }

    public Task ClicaEmExcluir()
    {
        return Aba.GetByRole(AriaRole.Button, new() { Name = "Excluir" }).ClickAsync();
    }

    public ILocator ObtemGrupo(string nome)
    {
        return Aba.GetByRole(AriaRole.Group, new() { Name = nome, Exact = true });
    }

    public Task<string[]> LeCampos()
    {
        return LeCampos(Aba.Locator("main"));
    }

    public Task<string[]> LeCampos(string grupo)
    {
        return LeCampos(ObtemGrupo(grupo));
    }

    public Task<List<string>> LeLinhas(string tabela)
    {
        return Aba.GetByRole(AriaRole.Table, new() { Name = tabela }).Locator("tbody tr").ReadTexts();
    }

    private static Task<string[]> LeCampos(ILocator parte)
    {
        return parte
            .Locator("input:not([type=hidden]), select")
            .EvaluateAllAsync<string[]>("campos => campos.map(x => x.selectedOptions ? x.selectedOptions[0].text : x.value)");
    }
}
