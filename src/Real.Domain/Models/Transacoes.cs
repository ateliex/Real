using System.DomainModel;
using System.Globalization;

namespace Real.Models;

/// <summary>
/// Liga o que foi comprado ou recebido, nas finanças, a quando e em qual conta o dinheiro se move, nos lançamentos.
/// </summary>
[Author("Claude Opus 5.6")]
public class Transacao : Entity
{
    public Guid Id { get; set; }

    public required string Descricao { get; set; }

    /// <summary>
    /// Dia da compra ou do recebimento. O dia em que a conta se move fica no lançamento.
    /// </summary>
    public required DateOnly Data { get; set; }

    public ICollection<Financa> Financas { get; set; } = new HashSet<Financa>();

    public ICollection<Lancamento> Lancamentos { get; set; } = new HashSet<Lancamento>();

    public Recorrencia? Recorrencia { get; set; }

    public Guid? RecorrenciaId { get; set; }

    /// <summary>
    /// Só há rateio com mais de um item comprado e mais de um lançamento. Um item sozinho, pago em parcelas, não divide nada.
    /// </summary>
    public bool TemRateio => Financas.Count > 1 && Lancamentos.Count > 1;

    /// <summary>
    /// A transação fecha quando não está vazia, os valores vão até os centavos e as finanças somam o mesmo que os
    /// lançamentos. Devolve a divergência, ou nulo se não houver.
    /// </summary>
    public DivergenciaTransacao? ObtemDivergencia()
    {
        var motivo = ObtemMotivoDaDivergencia();

        return motivo is null ? null : new DivergenciaTransacao { Transacao = this, Motivo = motivo };
    }

    /// <summary>
    /// Diz em que mês e com que valor cada finança conta na apuração por categoria, e por quais contas ela passou.
    /// </summary>
    public ICollection<ApuracaoFinanca> ApuraFinancas(RegimeApuracaoEnum regimeApuracaoId)
    {
        var partes = Rateia(regimeApuracaoId);

        return regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => FinancasEmOrdem
                .Select(x => new ApuracaoFinanca
                {
                    Financa = x,
                    ValoresPorConta = SomaPor(partes.Where(y => y.Financa == x), y => y.Lancamento.Conta),
                    Mes = x.Competencia,
                    Data = Data,
                    Valor = x.Valor
                })
                .ToList(),
            RegimeApuracaoEnum.Caixa => partes
                .Select(x => new ApuracaoFinanca
                {
                    Financa = x.Financa,
                    ValoresPorConta = [(x.Lancamento.Conta, x.Valor)],
                    Mes = x.Lancamento.Data,
                    Data = x.Lancamento.Data,
                    Valor = x.Valor
                })
                .ToList(),
            _ => throw new NotImplementedException()
        };
    }

    /// <summary>
    /// Diz em que mês e com que valor cada lançamento conta na apuração por conta, e de quais categorias ele é.
    /// </summary>
    public ICollection<ApuracaoLancamento> ApuraLancamentos(RegimeApuracaoEnum regimeApuracaoId)
    {
        var partes = Rateia(regimeApuracaoId);

        return regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => partes
                .GroupBy(x => (x.Lancamento, x.Financa.Competencia))
                .Select(x => new ApuracaoLancamento
                {
                    Lancamento = x.Key.Lancamento,
                    ValoresPorCategoria = SomaPorCategoria(x),
                    Mes = x.Key.Competencia,
                    Data = Data,
                    Valor = x.Sum(y => y.Valor)
                })
                .ToList(),
            RegimeApuracaoEnum.Caixa => LancamentosEmOrdem
                .Select(x => new ApuracaoLancamento
                {
                    Lancamento = x,
                    ValoresPorCategoria = SomaPorCategoria(partes.Where(y => y.Lancamento == x)),
                    Mes = x.Data,
                    Data = x.Data,
                    Valor = x.Valor
                })
                .ToList(),
            _ => throw new NotImplementedException()
        };
    }

    // As somas ficam por último: com casas a mais, o motivo delas poderia mostrar dois valores iguais.
    private string? ObtemMotivoDaDivergencia()
    {
        return ObtemMotivoDeEstarVazia() ?? ObtemMotivoDasCasasDecimais() ?? ObtemMotivoDasSomas();
    }

    private string? ObtemMotivoDeEstarVazia()
    {
        return Financas.Count == 0 && Lancamentos.Count == 0 ? "não tem finanças nem lançamentos" : null;
    }

    private string? ObtemMotivoDasCasasDecimais()
    {
        return Financas.Select(x => x.Valor)
            .Concat(Lancamentos.Select(x => x.Valor))
            .Where(x => x != decimal.Round(x, 2))
            .Select(x => EmPortugues($"o valor {x} tem mais de duas casas decimais"))
            .FirstOrDefault();
    }

    private string? ObtemMotivoDasSomas()
    {
        var valorFinancas = Financas.Sum(x => x.Valor);

        var valorLancamentos = Lancamentos.Sum(x => x.Valor);

        return valorFinancas == valorLancamentos
            ? null
            : EmPortugues($"as finanças somam {valorFinancas:N2} e os lançamentos, {valorLancamentos:N2}");
    }

    private static string EmPortugues(FormattableString motivo)
    {
        return motivo.ToString(CultureInfo.GetCultureInfo("pt-BR"));
    }

    // Quanto de cada finança foi pago em cada lançamento. O regime diz quem é dividido e, com isso, onde caem os centavos.
    private List<(Financa Financa, Lancamento Lancamento, decimal Valor)> Rateia(RegimeApuracaoEnum regimeApuracaoId)
    {
        return regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => Rateio.Divide(FinancasEmOrdem, x => x.Valor, LancamentosEmOrdem, x => x.Valor)
                .Select(x => (x.Dividido, x.Item, x.Valor))
                .ToList(),
            RegimeApuracaoEnum.Caixa => Rateio.Divide(LancamentosEmOrdem, x => x.Valor, FinancasEmOrdem, x => x.Valor)
                .Select(x => (x.Item, x.Dividido, x.Valor))
                .ToList(),
            _ => throw new NotImplementedException()
        };
    }

    private static List<(Categoria Categoria, DateOnly Competencia, decimal Valor)> SomaPorCategoria(
        IEnumerable<(Financa Financa, Lancamento Lancamento, decimal Valor)> partes)
    {
        return SomaPor(partes, x => (x.Financa.Categoria, x.Financa.Competencia))
            .Select(x => (x.Chave.Categoria, x.Chave.Competencia, x.Valor))
            .ToList();
    }

    // Da maior parte para a menor.
    private static List<(T Chave, decimal Valor)> SomaPor<T>(
        IEnumerable<(Financa Financa, Lancamento Lancamento, decimal Valor)> partes,
        Func<(Financa Financa, Lancamento Lancamento, decimal Valor), T> chave)
    {
        return partes
            .GroupBy(chave)
            .Select(x => (Chave: x.Key, Valor: x.Sum(y => y.Valor)))
            .OrderByDescending(x => Math.Abs(x.Valor))
            .ToList();
    }

    // A ordem é sempre a mesma, para que os centavos caiam no mesmo lugar ao apurar cada mês. O Id só desempata.
    private List<Financa> FinancasEmOrdem => Financas.OrderBy(x => x.Competencia).ThenBy(x => x.Id).ToList();

    private List<Lancamento> LancamentosEmOrdem => Lancamentos.OrderBy(x => x.Data).ThenBy(x => x.Id).ToList();
}

/// <summary>
/// Diz por que uma transação não fecha.
/// </summary>
[Author("Claude Opus 5.6")]
public class DivergenciaTransacao : ValueObject
{
    public required Transacao Transacao { get; init; }

    public required string Motivo { get; init; }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Transacao;

        yield return Motivo;
    }
}

/// <summary>
/// Divide valores entre itens, na proporção do que cada item vale. A conta é feita sobre o total acumulado, descontando
/// o que já foi dividido, e o centavo que sobra vai para o item mais caro. Assim, no fim, cada item recebe o que vale.
/// Os estornos, que têm o sinal contrário ao do total, são divididos à parte, para não inflar a proporção das compras.
/// </summary>
[Author("Claude Opus 5.6")]
internal static class Rateio
{
    public static IEnumerable<(TDividido Dividido, TItem Item, decimal Valor)> Divide<TDividido, TItem>(
        IEnumerable<TDividido> divididos,
        Func<TDividido, decimal> valorDividido,
        IReadOnlyList<TItem> itens,
        Func<TItem, decimal> valorItem)
    {
        var valores = itens.Select(valorItem).ToArray();

        var sinalDoEstorno = valores.Sum() > 0 ? -1 : 1;

        var porEstorno = divididos.ToLookup(x => Math.Sign(valorDividido(x)) == sinalDoEstorno);

        var estornos = SeparaEstornos(porEstorno[true].Sum(valorDividido), valores, sinalDoEstorno);

        var compras = valores.Zip(estornos, (valor, estorno) => valor - estorno).ToArray();

        // Uma parte zerada só interessa quando não havia o que dividir.
        return DivideNaOrdem(porEstorno[false], valorDividido, compras)
            .Concat(DivideNaOrdem(porEstorno[true], valorDividido, estornos))
            .Select(x => (x.Dividido, Item: itens[x.Indice], x.Valor))
            .Where(x => x.Valor != 0 || valorDividido(x.Dividido) == 0 || valorItem(x.Item) == 0);
    }

    // Quanto dos estornos cabe a cada item. Primeiro, aos itens que também são estorno; o que passar deles, como um
    // desconto, abate as compras.
    private static decimal[] SeparaEstornos(decimal valorEstornos, decimal[] valores, int sinalDoEstorno)
    {
        var estornos = valores.Select(x => Math.Sign(x) == sinalDoEstorno ? x : 0).ToArray();

        var excesso = valorEstornos - estornos.Sum();

        if (Math.Sign(excesso) != sinalDoEstorno)
        {
            return DivideAcumulado(valorEstornos, estornos);
        }

        var compras = valores.Zip(estornos, (valor, estorno) => valor - estorno).ToArray();

        return estornos.Zip(DivideAcumulado(excesso, compras), (estorno, parte) => estorno + parte).ToArray();
    }

    private static IEnumerable<(TDividido Dividido, int Indice, decimal Valor)> DivideNaOrdem<TDividido>(
        IEnumerable<TDividido> divididos,
        Func<TDividido, decimal> valorDividido,
        decimal[] valores)
    {
        var acumulado = 0m;

        var partesAnteriores = new decimal[valores.Length];

        foreach (var dividido in divididos)
        {
            acumulado += valorDividido(dividido);

            var partes = DivideAcumulado(acumulado, valores);

            for (var i = 0; i < partes.Length; i++)
            {
                yield return (dividido, i, partes[i] - partesAnteriores[i]);
            }

            partesAnteriores = partes;
        }
    }

    private static decimal[] DivideAcumulado(decimal acumulado, decimal[] valores)
    {
        if (valores.Length == 0)
        {
            return [];
        }

        var total = valores.Sum();

        // Se os itens somam zero, não há proporção, e tudo sobra para o mais caro. Só ocorre na transação que não fecha.
        var partes = valores
            .Select(x => total == 0 ? 0 : decimal.Round(acumulado * x / total, 2, MidpointRounding.ToZero))
            .ToArray();

        var maisCaro = valores.Index().MaxBy(x => Math.Abs(x.Item)).Index;

        partes[maisCaro] += acumulado - partes.Sum();

        return partes;
    }
}
