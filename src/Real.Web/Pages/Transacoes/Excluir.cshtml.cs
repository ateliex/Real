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

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            Transacao = await _consultaTransacao.ConsultaTransacao(id);

            return Page();
        }
        catch (EntityNotFoundException<Transacao>)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        try
        {
            Transacao = await _consultaTransacao.ConsultaTransacao(id);

            await _exclusaoTransacao.ExcluiTransacao(id);

            AddTempSuccessMessage("Transação excluída com sucesso");

            return RedirectToPage("/Categorias/Index", new { Competencia = Transacao.Data.ToString("yyyy-MM") });
        }
        catch (EntityNotFoundException<Transacao>)
        {
            return NotFound();
        }
    }
}
