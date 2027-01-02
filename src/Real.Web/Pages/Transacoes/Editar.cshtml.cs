using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Real.Models;
using System.DomainModel;

namespace Real.Pages.Transacoes;

public class EditarModel : TransacaoFormPageModel
{
    private readonly ConsultaTransacaoInterface _consultaTransacao;

    private readonly CorrecaoTransacaoInterface _correcaoTransacao;

    private TransacaoDataModel? _transacao;

    public EditarModel(
        ConsultaTransacaoInterface consultaTransacao,
        CorrecaoTransacaoInterface correcaoTransacao,
        ConsultaCategoriasInterface consultaCategorias,
        ConsultaContasInterface consultaContas)
        : base(consultaCategorias, consultaContas)
    {
        _consultaTransacao = consultaTransacao;

        _correcaoTransacao = correcaoTransacao;
    }

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    /// <summary>
    /// A versão que a pessoa leu ao abrir a página. Vai e volta com o formulário.
    /// </summary>
    [BindProperty]
    public byte[]? Version { get; set; }

    public Task<IActionResult> OnGetAsync()
    {
        Version = _transacao!.Version;

        return ShowForm(TransacaoSeparadaFormModel.MapFrom(_transacao));
    }

    public Task<IActionResult> OnPostAsync()
    {
        return SubmitForm(CorrigeTransacao, "Transação corrigida com sucesso");
    }

    private async Task<Guid> CorrigeTransacao(TransacaoInputModel correcao)
    {
        correcao.Version = Version;

        await _correcaoTransacao.CorrigeTransacao(Id, correcao);

        return Id;
    }

    // A transação pode ter uma categoria ou uma conta que saiu de uso. Sem ela na lista, seria preciso escolher outra.
    protected override async Task<IEnumerable<CategoriaDataModel>> ConsultaCategorias()
    {
        var categorias = await base.ConsultaCategorias();

        return categorias.UnionBy(_transacao?.Financas.Select(x => x.Categoria) ?? [], x => x.Id);
    }

    protected override async Task<IEnumerable<ContaDataModel>> ConsultaContas()
    {
        var contas = await base.ConsultaContas();

        return contas.UnionBy(_transacao?.Lancamentos.Select(x => x.Conta) ?? [], x => x.Id);
    }

    // Toda ação da página precisa da transação, também a de adicionar ou remover uma linha.
    public override async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        try
        {
            _transacao = await _consultaTransacao.ConsultaTransacao(Id);
        }
        catch (EntityNotFoundException<Transacao>)
        {
            // Se ela foi excluída depois que a página abriu, a pessoa vê o motivo da recusa e não perde o que preencheu.
            if (!HttpMethods.IsPost(Request.Method))
            {
                context.Result = NotFound();

                return;
            }
        }

        await next();
    }
}
