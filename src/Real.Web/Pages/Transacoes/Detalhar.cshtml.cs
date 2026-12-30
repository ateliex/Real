using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Real.Models;
using System.DomainModel;

namespace Real.Pages.Transacoes;

public class DetalharModel : PageModel
{
    private readonly ConsultaTransacaoInterface _consultaTransacao;

    public DetalharModel(ConsultaTransacaoInterface consultaTransacao)
    {
        _consultaTransacao = consultaTransacao;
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
}
