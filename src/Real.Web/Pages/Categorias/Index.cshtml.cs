using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Real.Models;
using System.ComponentModel;

namespace Real.Pages.Categorias;

public class IndexModel : PageModel
{
    private readonly ApuracaoInterface _apuracaoInterface;

    private readonly ILogger<IndexModel> _logger;

    [BindProperty(SupportsGet = true)]
    [DisplayName("Competência")]
    public DateOnly? Competencia { get; set; }

    [BindProperty(SupportsGet = true)]
    public ModoVisualizacaoEnum ModoVisualizacao { get; set; } = ModoVisualizacaoEnum.Tabela;

    [BindProperty(SupportsGet = true)]
    public OrdemEnum Ordem { get; set; } = OrdemEnum.Padrao;

    [BindProperty(SupportsGet = true)]
    public RegimeApuracaoEnum RegimeApuracao { get; set; } = RegimeApuracaoEnum.Competencia;

    [BindProperty(SupportsGet = true)]
    public bool ExibirTodasCategorias { get; set; } = false;

    public ApuracaoFinancasPorCategoriaModel Apuracao { get; set; }

    public List<CategoriaApuradaModel> Receitas { get; set; }

    public List<CategoriaApuradaModel> Despesas { get; set; }

    public IndexModel(
        ApuracaoInterface apuracaoInterface,
        ILogger<IndexModel> logger)
    {
        _apuracaoInterface = apuracaoInterface;
        _logger = logger;
    }

    public async Task OnGet()
    {
        var hoje = DateTime.Today;

        if (Competencia == null)
        {
            Competencia = DateOnly.FromDateTime(hoje);
        }

        var competencia = Competencia.Value;

        var apuracaoCategorias = await _apuracaoInterface.ApurarCategoriasDoMes(competencia, RegimeApuracao);

        var apuracaoCategoriasModel = await MapFrom(apuracaoCategorias);

        Apuracao = apuracaoCategoriasModel;
    }

    private async Task<ApuracaoFinancasPorCategoriaModel> MapFrom(ApuracaoCategoriasDataModel apuracaoCategorias)
    {
        var receitas = MapFrom(apuracaoCategorias.Receitas);

        var despesas = MapFrom(apuracaoCategorias.Despesas);

        //

        switch (Ordem)
        {
            case OrdemEnum.Padrao:
                Receitas = receitas
                    .OrderBy(x => x.Ordem)
                    .ToList();

                Despesas = despesas
                    .OrderBy(x => x.Ordem)
                    .ToList();

                break;
            case OrdemEnum.Decrescente:
                Receitas = receitas
                    .OrderBy(x => x.Valor)
                    .ToList();

                Despesas = despesas
                    .OrderBy(x => x.Valor)
                    .ToList();

                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        //

        var apuracao = new ApuracaoFinancasPorCategoriaModel
        {
            Competencia = apuracaoCategorias.Competencia,
            StatusId = StatusApuracaoEnum.Aberta,
            ValorAcumuladoAnterior = apuracaoCategorias.ValorAcumuladoAnterior,
            ValorAcumuladoTotal = apuracaoCategorias.ValorAcumulado,
            ValorSaldoTotal = apuracaoCategorias.ValorSaldo,
            ValorReceitasTotal = apuracaoCategorias.ValorReceitas,
            ValorDespesasTotal = apuracaoCategorias.ValorDespesas,
        };

        return await Task.FromResult(apuracao);
    }

    private List<CategoriaApuradaModel> MapFrom(IEnumerable<ApuracaoCategoriaDataModel> apuracoesCategoria)
    {
        var apuracaoCategoriaList = new List<CategoriaApuradaModel>();

        foreach (var apuracaoCategoria in apuracoesCategoria)
        {
            if (apuracaoCategoria.TemMovimento || ExibirTodasCategorias)
            {
                var item = new CategoriaApuradaModel
                {
                    CategoriaId = apuracaoCategoria.CategoriaId,
                    CategoriaNome = apuracaoCategoria.Categoria.Nome!,
                    AplicaReceita = apuracaoCategoria.Categoria.AplicaReceita,
                    AplicaDespesa = apuracaoCategoria.Categoria.AplicaDespesa,
                    Ordem = apuracaoCategoria.Categoria.Ordem.Value,
                    BiIcon = apuracaoCategoria.Categoria.BiIcon!,
                    Valor = apuracaoCategoria.Valor,
                    Financas = apuracaoCategoria.Financas.Select(MapFrom).ToList(),
                    Previsao = apuracaoCategoria.TemPrevisao ? MapPrevisaoFrom(apuracaoCategoria) : null
                };

                apuracaoCategoriaList.Add(item);
            }
        }

        return apuracaoCategoriaList;
    }

    private static FinancaPorCategoriaModel MapFrom(FinancaDataModel financa)
    {
        return new FinancaPorCategoriaModel
        {
            FinancaId = financa.Id,
            TransacaoId = financa.TransacaoId,
            Competencia = financa.Competencia,
            Data = financa.Data,
            Descricao = financa.Descricao,
            Valor = financa.Valor,
            ValorAntesDoRateio = financa.ValorAntesDoRateio,
            EhRecorrente = financa.EhRecorrente,
            Contas = financa.ValoresPorConta
                .Select(x => new ContaPorFinancaModel { Nome = x.Conta.Nome, TipoContaId = x.Conta.TipoContaId, Valor = x.Valor })
                .ToList()
        };
    }

    private static PrevisaoPorCategoriaModel MapPrevisaoFrom(ApuracaoCategoriaDataModel apuracaoCategoria)
    {
        return new PrevisaoPorCategoriaModel
        {
            ValorPrevisto = apuracaoCategoria.ValorPrevisto,
            ValorRestante = apuracaoCategoria.ValorRestante,
            ValorExcedente = apuracaoCategoria.ValorExcedente,
            EstaDentroPrevisto = apuracaoCategoria.EstaDentroPrevisto
        };
    }
}
