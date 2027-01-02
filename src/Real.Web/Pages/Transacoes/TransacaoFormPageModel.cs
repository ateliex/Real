using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Real.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Real.Pages.Transacoes;

/// <summary>
/// O formulário de registrar e de corrigir. Ele tem duas formas, a simples e a separada, e só uma delas vem preenchida.
/// </summary>
public abstract class TransacaoFormPageModel : FormPageModel
{
    private readonly ConsultaCategoriasInterface _consultaCategorias;

    private readonly ConsultaContasInterface _consultaContas;

    protected TransacaoFormPageModel(ConsultaCategoriasInterface consultaCategorias, ConsultaContasInterface consultaContas)
    {
        _consultaCategorias = consultaCategorias;

        _consultaContas = consultaContas;
    }

    public TransacaoSimplesFormModel? Simples { get; private set; }

    public TransacaoSeparadaFormModel? Separada { get; private set; }

    public string? MotivoDaRecusa { get; private set; }

    public SelectList Categorias { get; private set; } = null!;

    public SelectList Contas { get; private set; } = null!;

    /// <summary>
    /// Mostra os seis campos, se eles bastarem, ou as partes separadas.
    /// </summary>
    protected Task<IActionResult> ShowForm(TransacaoSeparadaFormModel transacao)
    {
        Simples = transacao.JuntaOrDefault();

        Separada = Simples is null ? transacao : null;

        return ShowForm();
    }

    /// <summary>
    /// Envia o que foi preenchido e abre os detalhes, ou mostra o motivo da recusa.
    /// </summary>
    protected async Task<IActionResult> SubmitForm(Func<TransacaoInputModel, Task<Guid>> submit, string successMessage)
    {
        var transacao = await ReadForm();

        if (!ModelState.IsValid)
        {
            return await ShowForm();
        }

        try
        {
            var id = await submit(transacao.ToInput());

            AddTempSuccessMessage(successMessage);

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

        // Sem isso, a página mostraria os valores nas linhas em que eles estavam antes.
        ModelState.Clear();

        return await ShowForm(transacao);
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
        Categorias = new SelectList(await ConsultaCategorias(), nameof(CategoriaDataModel.Id), nameof(CategoriaDataModel.Nome));

        Contas = new SelectList(await ConsultaContas(), nameof(ContaDataModel.Id), nameof(ContaDataModel.Nome));

        return Page();
    }

    protected virtual async Task<IEnumerable<CategoriaDataModel>> ConsultaCategorias()
    {
        return await _consultaCategorias.ConsultaCategorias();
    }

    protected virtual async Task<IEnumerable<ContaDataModel>> ConsultaContas()
    {
        return await _consultaContas.ConsultaContas();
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
