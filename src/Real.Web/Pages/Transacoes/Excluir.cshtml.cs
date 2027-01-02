using Microsoft.AspNetCore.Mvc;
using Real.Models;
using System.DomainModel;

namespace Real.Pages.Transacoes;

public class ExcluirModel : FormPageModel
{
    private readonly ConsultaTransacaoInterface _consultaTransacao;

    private readonly ExclusaoTransacaoInterface _exclusaoTransacao;

    public ExcluirModel(ConsultaTransacaoInterface consultaTransacao, ExclusaoTransacaoInterface exclusaoTransacao)
    {
        _consultaTransacao = consultaTransacao;

        _exclusaoTransacao = exclusaoTransacao;
    }

    public TransacaoDataModel Transacao { get; private set; } = null!;

    /// <summary>
    /// Diz o mês que abre depois da exclusão. Volta com o formulário, porque a transação pode já ter sido excluída.
    /// </summary>
    [BindProperty]
    public DateOnly Data { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            Transacao = await _consultaTransacao.ConsultaTransacao(id);

            Data = Transacao.Data;

            return Page();
        }
        catch (EntityNotFoundException<Transacao>)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        await _exclusaoTransacao.ExcluiTransacao(id);

        AddTempSuccessMessage("Transação excluída com sucesso");

        return RedirectToPage("/Categorias/Index", new { Competencia = Data.ToString("yyyy-MM") });
    }
}
