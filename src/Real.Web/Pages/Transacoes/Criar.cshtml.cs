using Microsoft.AspNetCore.Mvc;
using Real.Models;

namespace Real.Pages.Transacoes;

public class CriarModel : TransacaoFormPageModel
{
    private readonly RegistroTransacaoInterface _registroTransacao;

    public CriarModel(
        RegistroTransacaoInterface registroTransacao,
        ConsultaCategoriasInterface consultaCategorias,
        ConsultaContasInterface consultaContas)
        : base(consultaCategorias, consultaContas)
    {
        _registroTransacao = registroTransacao;
    }

    public Task<IActionResult> OnGetAsync()
    {
        return ShowForm(new TransacaoSimplesFormModel().Separa());
    }

    public Task<IActionResult> OnPostAsync()
    {
        return SubmitForm(_registroTransacao.RegistraTransacao, "Transação registrada com sucesso");
    }
}
