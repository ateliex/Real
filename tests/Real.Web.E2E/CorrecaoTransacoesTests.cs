using Microsoft.Playwright;

namespace Real;

[TestClass]
public class CorrecaoTransacoesTests
{
    private static RealWebSession _web = null!;

    [TestMethod]
    public async Task Deve_corrigir_uma_compra_e_mostrar_a_transacao_corrigida()
    {
        var pagina = await RegistraCompra("-200,00");

        var erros = pagina.Aba.CollectErrors();

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        (await pagina.LeCampos()).Should()
            .Equal("Compra do mês fictícia", TestData.DiaRegistrado, TestData.Categoria, TestData.MesRegistrado, TestData.Conta, "-200,00");

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync("-210,00");

        await pagina.ClicaEmCorrigir();

        await pagina.Aba.WaitForURLAsync(detalhes);

        (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should().Contain("Transação corrigida com sucesso");

        (await pagina.LeLinhas("Finanças")).Should().Equal($"Compra do mês fictícia {TestData.Categoria} Despesa 11/2030 -210,00");

        (await pagina.LeLinhas("Lançamentos")).Should().Equal($"{TestData.Conta} 10/11/2030 -210,00");

        erros.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Deve_abrir_as_partes_separadas_quando_ha_mais_de_uma_financa()
    {
        var id = _web.UseDatabase(db => db.Transacoes.Single(x => x.Descricao == "Transação fictícia").Id);

        var pagina = await AbreDetalhes(id);

        await pagina.AbreCorrecao();

        (await pagina.LeCampos("Transação")).Should().Equal("Transação fictícia", TestData.Mes + "-10");

        new[] { await pagina.LeCampos("Finança 1"), await pagina.LeCampos("Finança 2") }.Should().BeEquivalentTo(new[]
        {
            new[] { "Finança fictícia", TestData.Categoria, TestData.Mes, "-100,00" },
            new[] { "Outra finança fictícia", TestData.OutraCategoria, TestData.Mes, "-23,45" }
        });

        new[] { await pagina.LeCampos("Lançamento 1"), await pagina.LeCampos("Lançamento 2") }.Should().BeEquivalentTo(new[]
        {
            new[] { TestData.Conta, TestData.Mes + "-10", "-61,73" },
            new[] { TestData.OutraConta, TestData.Ano + "-02-10", "-61,72" }
        });
    }

    [TestMethod]
    public async Task Deve_manter_o_que_o_formulario_deixa_de_mostrar()
    {
        var id = _web.UseDatabase(TestData.AdicionaTransacaoAntiga);

        var pagina = await AbreDetalhes(id);

        await pagina.AbreCorrecao();

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.ObtemGrupo("Finança 1").GetByLabel("Valor").FillAsync("-260,00");

        await pagina.PreencheFinanca(2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await pagina.Corrige();

        (await pagina.LeLinhas("Lançamentos")).Should().Equal($"{TestData.ContaInativa} Parcela fictícia 10/05/2019 -300,00");

        _web.UseDatabase(db => db.Lancamentos.Single(x => x.TransacaoId == id).ExtratoDescricao).Should().Be("EXTRATO FICTICIO");

        _web.UseDatabase(db => db.Transacoes.Where(x => x.Id == id).Select(x => x.Recorrencia!.Descricao).Single()).Should().Be("Recorrência fictícia");
    }

    [TestMethod]
    public async Task Deve_manter_a_categoria_e_a_conta_que_sairam_de_uso()
    {
        var id = _web.UseDatabase(TestData.AdicionaTransacaoAntiga);

        var pagina = await AbreDetalhes(id);

        await pagina.AbreCorrecao();

        await pagina.ObtemGrupo("Transação").GetByLabel("Descrição").FillAsync("Transação antiga corrigida");

        await pagina.Corrige();

        (await pagina.Aba.InnerTextAsync("main")).Should()
            .Contain("Transação antiga corrigida").And
            .Contain(TestData.CategoriaInativa).And
            .Contain(TestData.ContaInativa);
    }

    [TestMethod]
    public async Task Deve_mostrar_o_motivo_da_recusa_e_manter_o_que_foi_preenchido()
    {
        var pagina = await RegistraCompra("-200,00");

        await pagina.AbreCorrecao();

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync("-210,005");

        var preenchido = await pagina.LeCampos();

        await pagina.ClicaEmCorrigir();

        (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should()
            .Contain("A transação não foi corrigida: o valor -210,005 tem mais de duas casas decimais");

        (await pagina.LeCampos()).Should().Equal(preenchido);
    }

    [TestMethod]
    public async Task Deve_recusar_a_correcao_de_quem_abriu_a_transacao_antes_da_mudanca()
    {
        var pagina = await RegistraCompra("-200,00");

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        await CorrigeEmOutraJanela(detalhes, "-210,00");

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync("-220,00");

        // Insistir não adianta: a página continua com a versão que a pessoa leu.
        for (var tentativa = 1; tentativa <= 2; tentativa++)
        {
            await pagina.Aba.RunAndWaitForResponseAsync(pagina.ClicaEmCorrigir, x => x.Request.Method == "POST");

            (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should()
                .Contain("A transação não foi corrigida: a transação foi corrigida nesse meio-tempo");

            (await pagina.LeCampos()).Should().EndWith("-220,00");
        }

        await pagina.Aba.GotoAsync(detalhes);

        (await pagina.LeLinhas("Lançamentos")).Should().Equal($"{TestData.Conta} 10/11/2030 -210,00");
    }

    [TestMethod]
    public async Task Deve_recusar_a_correcao_mesmo_depois_de_adicionar_uma_linha()
    {
        var pagina = await RegistraCompra("-200,00");

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        await CorrigeEmOutraJanela(detalhes, "-210,00");

        await pagina.Adiciona("Adicionar finança", "Finança 2");

        await pagina.ObtemGrupo("Finança 1").GetByLabel("Valor").FillAsync("-160,00");

        await pagina.PreencheFinanca(2, "Camiseta fictícia", TestData.OutraCategoria, "-40,00");

        await pagina.ClicaEmCorrigir();

        (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should()
            .Contain("A transação não foi corrigida: a transação foi corrigida nesse meio-tempo");
    }

    [TestMethod]
    public async Task Deve_recusar_a_correcao_da_transacao_excluida_em_outra_janela()
    {
        var pagina = await RegistraCompra("-200,00");

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        var outraJanela = await TransacaoPage.Abre(_web, detalhes);

        await outraJanela.Exclui();

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync("-220,00");

        await pagina.ClicaEmCorrigir();

        (await pagina.Aba.GetByRole(AriaRole.Alert).InnerTextAsync()).Should()
            .Contain("A transação não foi corrigida: a transação foi excluída nesse meio-tempo");

        (await pagina.LeCampos()).Should().EndWith("-220,00");
    }

    [TestMethod]
    public async Task Deve_voltar_para_os_detalhes_ao_desistir_de_corrigir()
    {
        var pagina = await RegistraCompra("-200,00");

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync("-210,00");

        await pagina.Aba.GetByRole(AriaRole.Link, new() { Name = "Cancelar" }).ClickAsync();

        await pagina.Aba.WaitForURLAsync(detalhes);

        (await pagina.LeLinhas("Finanças")).Should().Equal($"Compra do mês fictícia {TestData.Categoria} Despesa 11/2030 -200,00");
    }

    [TestMethod]
    public async Task Deve_corrigir_com_a_tecla_Enter()
    {
        var pagina = await RegistraCompra("-200,00");

        var detalhes = pagina.Aba.Url;

        await pagina.AbreCorrecao();

        var valor = pagina.ObtemGrupo("Transação").GetByLabel("Valor");

        await valor.FillAsync("-210,00");

        await valor.PressAsync("Enter");

        await pagina.Aba.WaitForURLAsync(detalhes);

        (await pagina.LeLinhas("Lançamentos")).Should().Equal($"{TestData.Conta} 10/11/2030 -210,00");
    }

    private static async Task<TransacaoPage> RegistraCompra(string valor)
    {
        var pagina = await TransacaoPage.Abre(_web, "/Transacoes/Criar");

        await pagina.PreencheTransacaoSimples("Compra do mês fictícia", valor);

        await pagina.Registra();

        return pagina;
    }

    private static async Task CorrigeEmOutraJanela(string detalhes, string valor)
    {
        var pagina = await TransacaoPage.Abre(_web, detalhes);

        await pagina.AbreCorrecao();

        await pagina.ObtemGrupo("Transação").GetByLabel("Valor").FillAsync(valor);

        await pagina.Corrige();
    }

    private static Task<TransacaoPage> AbreDetalhes(Guid id)
    {
        return TransacaoPage.Abre(_web, "/Transacoes/Detalhar?id=" + id);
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
