using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Real.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Real.Pages.Transacoes;

/// <summary>
/// O formulário tem duas formas, a simples e a separada. Só uma delas vem preenchida.
/// </summary>
public class CriarModel : FormPageModel
{
    private readonly RegistroTransacaoInterface _registroTransacao;

    private readonly ConsultaCategoriasInterface _consultaCategorias;

    private readonly ConsultaContasInterface _consultaContas;

    public CriarModel(
        RegistroTransacaoInterface registroTransacao,
        ConsultaCategoriasInterface consultaCategorias,
        ConsultaContasInterface consultaContas)
    {
        _registroTransacao = registroTransacao;

        _consultaCategorias = consultaCategorias;

        _consultaContas = consultaContas;
    }

    public TransacaoSimplesFormModel? Simples { get; set; }

    public TransacaoSeparadaFormModel? Separada { get; set; }

    public string? MotivoDaRecusa { get; private set; }

    public SelectList Categorias { get; private set; } = null!;

    public SelectList Contas { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        Simples = new TransacaoSimplesFormModel();

        return await ShowForm();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var transacao = await ReadForm();

        if (!ModelState.IsValid)
        {
            return await ShowForm();
        }

        try
        {
            var id = await _registroTransacao.RegistraTransacao(transacao.ToInput());

            AddTempSuccessMessage("Transação registrada com sucesso");

            return RedirectToPage("./Detalhar", new { id });
        }
        catch (RegistroRecusadoException recusa)
        {
            MotivoDaRecusa = recusa.Message;

            return await ShowForm();
        }
    }

    public Task<IActionResult> OnPostAdicionarFinancaAsync()
    {
        return MudaLinhas(x => x.Financas.Add(new FinancaFormModel()));
    }

    public Task<IActionResult> OnPostRemoverFinancaAsync(int indice)
    {
        return MudaLinhas(x => x.Financas.RemoveAt(indice));
    }

    public Task<IActionResult> OnPostAdicionarLancamentoAsync()
    {
        return MudaLinhas(x => x.Lancamentos.Add(new LancamentoFormModel()));
    }

    public Task<IActionResult> OnPostRemoverLancamentoAsync(int indice)
    {
        return MudaLinhas(x => x.Lancamentos.RemoveAt(indice));
    }

    private async Task<IActionResult> MudaLinhas(Action<TransacaoSeparadaFormModel> muda)
    {
        var transacao = await ReadForm();

        if (HasUnreadableValue())
        {
            return await ShowForm();
        }

        muda(transacao);

        Simples = transacao.JuntaOrDefault();

        Separada = Simples is null ? transacao : null;

        // Sem isso, a página mostraria os valores nas linhas em que eles estavam antes.
        ModelState.Clear();

        return await ShowForm();
    }

    // Só a forma que veio é lida e validada.
    private async Task<TransacaoSeparadaFormModel> ReadForm()
    {
        if (Request.Form.Keys.Any(x => x.StartsWith(nameof(Separada))))
        {
            Separada = new TransacaoSeparadaFormModel();

            await TryUpdateModelAsync(Separada, nameof(Separada));

            return Separada;
        }

        Simples = new TransacaoSimplesFormModel();

        await TryUpdateModelAsync(Simples, nameof(Simples));

        return Simples.Separa();
    }

    // Um valor que não deu para ler se perderia ao mudar as linhas. Os campos vazios podem continuar vazios.
    private bool HasUnreadableValue()
    {
        return ModelState.Values.Any(x => x.Errors.Count > 0 && !string.IsNullOrWhiteSpace(x.AttemptedValue));
    }

    private async Task<IActionResult> ShowForm()
    {
        var categorias = await _consultaCategorias.ConsultaCategorias();

        Categorias = new SelectList(categorias, nameof(CategoriaDataModel.Id), nameof(CategoriaDataModel.Nome));

        var contas = await _consultaContas.ConsultaContas();

        Contas = new SelectList(contas, nameof(ContaDataModel.Id), nameof(ContaDataModel.Nome));

        return Page();
    }

    /// <summary>
    /// Em português, "200.50" seria lido como 20.050: o ponto só passa separando os milhares.
    /// </summary>
    public static string ObtemPadraoDoValor()
    {
        var formato = CultureInfo.CurrentCulture.NumberFormat;

        var milhar = Regex.Escape(formato.NumberGroupSeparator);

        var centavos = Regex.Escape(formato.NumberDecimalSeparator);

        return $@"\s*-?(\d+|\d{{1,3}}({milhar}\d{{3}})+)({centavos}\d+)?\s*";
    }
}
