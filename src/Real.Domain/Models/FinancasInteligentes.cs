namespace Real.Models;

public class PrevisaoInteligente : Financa
{
    public decimal ValorPrevisto { get; set; }

    public decimal? ValorOriginal { get; set; }

    public decimal? ValorExcedente { get; set; }

    public bool EstaDentroPrevisto
    {
        get
        {
            if (TipoFinancaId == TipoFinancaEnum.Receita)
            {
                if (Math.Abs(Valor) > Math.Abs(ValorPrevisto))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (Math.Abs(Valor) < Math.Abs(ValorPrevisto))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }

    public bool EstaForaPrevisto { get => !EstaDentroPrevisto; }

    public PrevisaoInteligente()
        : base(TipoRegistroEnum.Misto)
    {

    }
}

public class FinancasInteligentesProcuder
{
    private readonly DateTimeSnapshot _dateTimeSnapshot;

    public FinancasInteligentesProcuder(DateTimeSnapshot dateTimeSnapshot)
    {
        _dateTimeSnapshot = dateTimeSnapshot;
    }

    [Author("Marcelo Dias")]
    [Author("Claude Opus 5.6")]
    public async Task<ICollection<Financa>> Procude(IEnumerable<Financa> financas, TipoRegistroEnum tipoRegistroId)
    {
        var financasComuns = financas.Where(x => x.EhPrevisao == false);

        var previsoesIndeterminadas = financas.Where(x => x.EhPrevisao == true); //.Cast<PrevisaoIndeterminada>();

        var financasComunsPorCategoriaIdEMes = financasComuns.ToLookup(x => (x.CategoriaId, x.ObtemMes(tipoRegistroId)));

        var previsoesInteligentes = previsoesIndeterminadas.Select(previsao =>
        {
            var valorApurado = financasComunsPorCategoriaIdEMes[(previsao.CategoriaId, previsao.ObtemMes(tipoRegistroId))].Sum(x => x.Valor);

            return CriaPrevisaoInteligente(previsao, valorApurado);
        });

        List<Financa> list = [.. financasComuns, .. previsoesInteligentes];

        //var valorApurado = financasComunsPorConta.Where(x => x.Categoria != null).Sum(x => x.Valor);

        //valorApurado += financasAPrazoList.Where(x => x.CategoriaNome != null && x.EstaDentroPrevisto == true).Sum(x => x.Valor) ?? 0;

        return await Task.FromResult(list);
    }

    private PrevisaoInteligente CriaPrevisaoInteligente(Financa previsao, decimal valorApurado)
    {
        return new PrevisaoInteligente
        {
            Id = previsao.Id,
            TipoLancamentoId = previsao.TipoLancamentoId,
            TipoRegistroId = previsao.TipoRegistroId,
            TipoFinancaId = previsao.TipoFinancaId,
            Competencia = previsao.Competencia,
            Data = CalculaDataCorte(previsao.Data),
            Descricao = previsao.Descricao,
            Valor = CalculaValorPrevistoInteligente(previsao, valorPrevistoIndeterminado: previsao.Valor, valorApurado, out decimal? valorExcedente),
            ValorOriginal = previsao.Valor,
            ValorPrevisto = previsao.Valor,
            ValorExcedente = valorExcedente,
            Categoria = previsao.Categoria,
            CategoriaId = previsao.CategoriaId,
            Conta = previsao.Conta,
            ContaId = previsao.ContaId,
            EhPrevisao = true,
            Nivel = previsao.Nivel,
            Grupo = previsao.Grupo,
            GrupoId = previsao.GrupoId,
            Ordem = previsao.Ordem
        };
    }

    private decimal CalculaValorPrevistoInteligente(
        Financa previsaoIndeterminada,
        decimal valorPrevistoIndeterminado,
        decimal valorApurado,
        out decimal? valorExcedente)
    {
        var valorPrevistoIndeterminadoAbsoluto = Math.Abs(valorPrevistoIndeterminado);
        var valorApuradoAbsoluto = Math.Abs(valorApurado);

        decimal valorPrevistoInteligente;

        var dataCorte = CalculaDataCorte(previsaoIndeterminada.Data);

        if (dataCorte >= _dateTimeSnapshot.GetDateTime().Date)
        {
            if (valorApuradoAbsoluto > valorPrevistoIndeterminadoAbsoluto)
            {
                valorExcedente = valorApuradoAbsoluto - valorPrevistoIndeterminadoAbsoluto;

                valorPrevistoInteligente = 0;
            }
            else
            {
                valorExcedente = null;

                if (previsaoIndeterminada.TipoFinancaId == TipoFinancaEnum.Receita)
                {
                    valorPrevistoInteligente = valorPrevistoIndeterminadoAbsoluto - valorApuradoAbsoluto;
                }
                else
                {
                    valorPrevistoInteligente = -(valorPrevistoIndeterminadoAbsoluto - valorApuradoAbsoluto);
                }
            }
        }
        else
        {
            valorExcedente = valorApuradoAbsoluto - valorPrevistoIndeterminadoAbsoluto;

            valorPrevistoInteligente = 0;
        }

        return valorPrevistoInteligente;
    }

    private DateTime CalculaDataCorte(DateTime data)
    {
        var dataNoMesQueVira = data.AddMonths(1);

        var dataCorte = dataNoMesQueVira.AddDays(-dataNoMesQueVira.Day);

        return dataCorte;
    }
}
