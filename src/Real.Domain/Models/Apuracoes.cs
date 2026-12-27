using Real.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Intrinsics.Arm;
using System.DomainModel;
using System.Drawing;

namespace Real.Models;

public enum RegimeApuracaoEnum
{
    Competencia = 1,
    Caixa = 2
}

public enum StatusApuracaoEnum
{
    Aberta,
    Fechada
}

public class Apuracao
{
    public DateOnly Competencia { get; set; }

    public StatusApuracaoEnum? StatusId { get; set; }

    public decimal? ValorPorCompetencia { get; set; }

    public decimal? ValorPorData { get; set; }

    public string? Observacao { get; set; }

    //public ICollection<Lancamento> ObtemLancamentosPorCompetencia()
    //{
    //    var dataInicio = Competencia;
    //    var dataFim = Competencia.AddMonths(1);

    //    var lancamentos = Conta.Lancamentos.Where(x => true
    //        && x.Competencia >= dataInicio
    //        && x.Competencia < dataFim);

    //    return lancamentos.ToList();
    //}

    //public ICollection<Lancamento> ObtemLancamentosPorData()
    //{
    //    var dataInicio = Competencia.ToDateTime(TimeOnly.MinValue);
    //    var dataFim = Competencia.AddMonths(1).ToDateTime(TimeOnly.MinValue);

    //    var lancamentos = Conta.Lancamentos.Where(x => true
    //        && x.Data >= dataInicio
    //        && x.Data < dataFim);

    //    return lancamentos.ToList();
    //}
}

[Author("Claude Opus 5.6")]
public class ApuracaoService
{
    private readonly TransacoesRepositoryInterface _transacoesRepository;

    private readonly PrevisoesRepositoryInterface _previsoesRepository;

    private readonly CategoriasRepositoryInterface _categoriasRepository;

    private readonly ContasRepositoryInterface _contasRepository;

    private readonly DateTimeSnapshot _dateTimeSnapshot;

    public ApuracaoService(
        TransacoesRepositoryInterface transacoesRepository,
        PrevisoesRepositoryInterface previsoesRepository,
        CategoriasRepositoryInterface categoriasRepository,
        ContasRepositoryInterface contasRepository,
        DateTimeSnapshot dateTimeSnapshot)
    {
        _transacoesRepository = transacoesRepository;

        _previsoesRepository = previsoesRepository;

        _categoriasRepository = categoriasRepository;

        _contasRepository = contasRepository;

        _dateTimeSnapshot = dateTimeSnapshot;
    }

    /// <summary>
    /// Traz só os meses em que a categoria tem movimento ou previsão.
    /// </summary>
    public async Task<ApuracaoCategorias> ApurarCategoriasDoAno(int ano, RegimeApuracaoEnum regimeApuracaoId)
    {
        var inicio = new DateOnly(ano, 1, 1);

        var categorias = await ApurarCategorias(inicio, inicio.AddYears(1), regimeApuracaoId);

        return await TotalizaCategorias(inicio, categorias.Where(x => x.TemMovimento), regimeApuracaoId);
    }

    /// <summary>
    /// Traz todas as categorias, mesmo as que não têm movimento.
    /// </summary>
    public async Task<ApuracaoCategorias> ApurarCategoriasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId)
    {
        var inicio = PrimeiroDiaDoMes(competencia);

        var categorias = await ApurarCategorias(inicio, inicio.AddMonths(1), regimeApuracaoId);

        return await TotalizaCategorias(inicio, categorias, regimeApuracaoId);
    }

    /// <summary>
    /// Traz todas as contas, mesmo as que não têm movimento.
    /// </summary>
    public async Task<ApuracaoContas> ApurarContasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId)
    {
        var inicio = PrimeiroDiaDoMes(competencia);

        var contas = await ApurarContas(inicio, regimeApuracaoId);

        var categorias = await ApurarCategorias(inicio, inicio.AddMonths(1), regimeApuracaoId);

        var valorAnterior = await _transacoesRepository.ObtemValorDosLancamentosAntesDe(inicio, regimeApuracaoId);

        return new ApuracaoContas
        {
            Competencia = inicio,
            CreditosAReceber = contas.Where(x => x.Conta.TipoContaId == TipoContaEnum.ContaCreditoAReceber).ToList(),
            CreditosAPagar = contas.Where(x => x.Conta.TipoContaId == TipoContaEnum.ContaCreditoAPagar).ToList(),
            Debitos = contas.Where(x => x.Conta.TipoContaId == TipoContaEnum.ContaDebito).ToList(),
            SemConta = categorias.Where(x => x.ValorRestante != 0).ToList(),
            ValorAcumuladoAnterior = valorAnterior + await ObtemValorRestanteAntesDe(inicio)
        };
    }

    private async Task<ApuracaoCategorias> TotalizaCategorias(
        DateOnly inicio,
        IEnumerable<ApuracaoCategoria> categorias,
        RegimeApuracaoEnum regimeApuracaoId)
    {
        var valorAnterior = await _transacoesRepository.ObtemValorDasFinancasAntesDe(inicio, regimeApuracaoId);

        return new ApuracaoCategorias
        {
            Competencia = inicio,
            Receitas = categorias.Where(x => x.TipoFinancaId == TipoFinancaEnum.Receita).ToList(),
            Despesas = categorias.Where(x => x.TipoFinancaId == TipoFinancaEnum.Despesa).ToList(),
            ValorAcumuladoAnterior = valorAnterior + await ObtemValorRestanteAntesDe(inicio)
        };
    }

    /// <summary>
    /// Soma o que ainda resta das previsões nos meses anteriores ao informado. É igual nos dois regimes.
    /// </summary>
    private async Task<decimal> ObtemValorRestanteAntesDe(DateOnly mes)
    {
        var mesAtual = PrimeiroDiaDoMes(Hoje);

        // De mês encerrado não resta nada.
        if (mes <= mesAtual)
        {
            return 0;
        }

        var categorias = await ApurarCategorias(mesAtual, mes, RegimeApuracaoEnum.Competencia);

        return categorias.Sum(x => x.ValorRestante);
    }

    // Uma linha para cada categoria e tipo, em cada mês do período.
    private async Task<ICollection<ApuracaoCategoria>> ApurarCategorias(DateOnly inicio, DateOnly fim, RegimeApuracaoEnum regimeApuracaoId)
    {
        var financas = await ApurarFinancas(inicio, fim, regimeApuracaoId);

        // Em caixa, quem consome a previsão são as compras do mês, e não as faturas que vencem nele.
        var financasDaCompetencia = regimeApuracaoId == RegimeApuracaoEnum.Competencia
            ? financas
            : await ApurarFinancas(inicio, fim, RegimeApuracaoEnum.Competencia);

        var previsoes = (await _previsoesRepository.ConsultaPrevisoes(inicio, fim))
            .ToLookup(x => (x.Mes, x.CategoriaId, x.TipoFinancaId));

        var linhas =
            from categoria in await _categoriasRepository.ObtemCategorias()
            from tipoFinancaId in new[] { TipoFinancaEnum.Receita, TipoFinancaEnum.Despesa }
            from mes in MesesEntre(inicio, fim)
            select new ApuracaoCategoria
            {
                Competencia = mes,
                Categoria = categoria,
                CategoriaId = categoria.Id,
                TipoFinancaId = tipoFinancaId,
                Hoje = Hoje,
                Financas = financas[(mes, categoria.Id, tipoFinancaId)].ToList(),
                Previsao = previsoes[(mes, categoria.Id, tipoFinancaId)].SingleOrDefault(),
                ValorConsumido = financasDaCompetencia[(mes, categoria.Id, tipoFinancaId)].Sum(x => x.Valor)
            };

        return linhas.Where(x => x.TemMovimento || x.CategoriaAplicaTipo).ToList();
    }

    private async Task<ILookup<(DateOnly Mes, string CategoriaId, TipoFinancaEnum TipoFinancaId), ApuracaoFinanca>> ApurarFinancas(
        DateOnly inicio,
        DateOnly fim,
        RegimeApuracaoEnum regimeApuracaoId)
    {
        var transacoes = await _transacoesRepository.ConsultaTransacoes(inicio, fim, regimeApuracaoId);

        return transacoes
            .SelectMany(x => x.ApuraFinancas(regimeApuracaoId))
            .OrderBy(x => x.Data)
            .ToLookup(x => (x.Mes, x.Financa.CategoriaId, x.Financa.TipoFinancaId));
    }

    private async Task<ICollection<ApuracaoConta>> ApurarContas(DateOnly mes, RegimeApuracaoEnum regimeApuracaoId)
    {
        var transacoes = await _transacoesRepository.ConsultaTransacoes(mes, mes.AddMonths(1), regimeApuracaoId);

        var lancamentos = transacoes
            .SelectMany(x => x.ApuraLancamentos(regimeApuracaoId))
            .OrderBy(x => x.Lancamento.Data)
            .ToLookup(x => (x.Mes, x.Lancamento.ContaId));

        var contas = await _contasRepository.ObtemContas();

        return contas
            .Select(x => new ApuracaoConta
            {
                Competencia = mes,
                Conta = x,
                ContaId = x.Id,
                Hoje = Hoje,
                Lancamentos = lancamentos[(mes, x.Id)].ToList()
            })
            .ToList();
    }

    private DateOnly Hoje => DateOnly.FromDateTime(_dateTimeSnapshot.GetDateTime());

    private static IEnumerable<DateOnly> MesesEntre(DateOnly inicio, DateOnly fim)
    {
        for (var mes = inicio; mes < fim; mes = mes.AddMonths(1))
        {
            yield return mes;
        }
    }

    private static DateOnly PrimeiroDiaDoMes(DateOnly data)
    {
        return new DateOnly(data.Year, data.Month, 1);
    }
}

[Author("Claude Opus 5.6")]
public class ApuracaoCategorias : ValueObject
{
    /// <summary>
    /// Primeiro mês do período apurado.
    /// </summary>
    public required DateOnly Competencia { get; init; }

    public required ICollection<ApuracaoCategoria> Receitas { get; init; }

    public required ICollection<ApuracaoCategoria> Despesas { get; init; }

    public required decimal ValorAcumuladoAnterior { get; init; }

    public decimal ValorReceitas => Receitas.Sum(x => x.Valor);

    public decimal ValorDespesas => Despesas.Sum(x => x.Valor);

    public decimal ValorSaldo => ValorReceitas + ValorDespesas;

    public decimal ValorAcumulado => ValorAcumuladoAnterior + ValorSaldo;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Competencia;
        yield return ValorReceitas;
        yield return ValorDespesas;
        yield return ValorAcumuladoAnterior;
    }
}

/// <summary>
/// O que uma categoria recebeu ou gastou num mês, e o que ainda se espera dela até o fim do mês.
/// </summary>
[Author("Claude Opus 5.6")]
public class ApuracaoCategoria : ValueObject
{
    public required DateOnly Competencia { get; init; }

    public required Categoria Categoria { get; init; }

    public required string CategoriaId { get; init; }

    public required TipoFinancaEnum TipoFinancaId { get; init; }

    public required DateOnly Hoje { get; init; }

    public required ICollection<ApuracaoFinanca> Financas { get; init; }

    public required Previsao? Previsao { get; init; }

    /// <summary>
    /// Soma das finanças com competência no mês, realizadas ou não. Consome a previsão nos dois regimes.
    /// </summary>
    public required decimal ValorConsumido { get; init; }

    public decimal Valor => ValorRealizado + ValorTransacoesPrevistas + ValorRestante;

    public decimal ValorPrevisto => Previsao?.Valor ?? 0;

    public decimal ValorRealizado => Financas.Where(x => x.Data <= Hoje).Sum(x => x.Valor);

    /// <summary>
    /// Soma das transações com data futura.
    /// </summary>
    public decimal ValorTransacoesPrevistas => Financas.Where(x => x.Data > Hoje).Sum(x => x.Valor);

    public decimal ValorRestante => Previsao?.CalculaRestante(ValorConsumido, Hoje) ?? 0;

    public decimal ValorExcedente => Previsao?.CalculaExcedente(ValorConsumido, Hoje) ?? 0;

    /// <summary>
    /// Gastou até o previsto ou recebeu pelo menos o previsto.
    /// </summary>
    public bool EstaDentroPrevisto => TipoFinancaId == TipoFinancaEnum.Receita ? ValorExcedente >= 0 : ValorExcedente <= 0;

    public bool TemMovimento => Financas.Count > 0 || Previsao is not null;

    public bool CategoriaAplicaTipo => TipoFinancaId == TipoFinancaEnum.Receita ? Categoria.AplicaReceita : Categoria.AplicaDespesa;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Competencia;
        yield return CategoriaId;
        yield return TipoFinancaId;
        yield return Valor;
    }
}

[Author("Claude Opus 5.6")]
public class ApuracaoContas : ValueObject
{
    public required DateOnly Competencia { get; init; }

    public required ICollection<ApuracaoConta> CreditosAReceber { get; init; }

    public required ICollection<ApuracaoConta> CreditosAPagar { get; init; }

    public required ICollection<ApuracaoConta> Debitos { get; init; }

    /// <summary>
    /// Categorias em que ainda resta previsão. A previsão não diz em qual conta o dinheiro vai se mover.
    /// </summary>
    public required ICollection<ApuracaoCategoria> SemConta { get; init; }

    public required decimal ValorAcumuladoAnterior { get; init; }

    public decimal ValorCreditosAReceber => CreditosAReceber.Sum(x => x.Valor);

    public decimal ValorCreditosAPagar => CreditosAPagar.Sum(x => x.Valor);

    public decimal ValorSaldo => ValorCreditosAReceber + ValorCreditosAPagar;

    public decimal ValorDebitos => Debitos.Sum(x => x.Valor);

    public decimal ValorSaldoComDebitos => ValorSaldo + ValorDebitos;

    public decimal ValorSemConta => SemConta.Sum(x => x.ValorRestante);

    public decimal ValorAcumulado => ValorAcumuladoAnterior + ValorSaldoComDebitos + ValorSemConta;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Competencia;
        yield return ValorCreditosAReceber;
        yield return ValorCreditosAPagar;
        yield return ValorDebitos;
        yield return ValorSemConta;
        yield return ValorAcumuladoAnterior;
    }
}

/// <summary>
/// O que já se moveu numa conta no mês e o que ainda vai se mover.
/// </summary>
[Author("Claude Opus 5.6")]
public class ApuracaoConta : ValueObject
{
    public required DateOnly Competencia { get; init; }

    public required Conta Conta { get; init; }

    public required Guid ContaId { get; init; }

    public required DateOnly Hoje { get; init; }

    public required ICollection<ApuracaoLancamento> Lancamentos { get; init; }

    public decimal Valor => ValorRealizado + ValorTransacoesPrevistas;

    public decimal ValorRealizado => Lancamentos.Where(x => x.Data <= Hoje).Sum(x => x.Valor);

    /// <summary>
    /// Soma das transações com data futura.
    /// </summary>
    public decimal ValorTransacoesPrevistas => Lancamentos.Where(x => x.Data > Hoje).Sum(x => x.Valor);

    /// <summary>
    /// O que já foi pago de uma conta a pagar ou recebido de uma conta a receber.
    /// </summary>
    public decimal ValorPago => Pagamentos.Where(x => x.Data <= Hoje).Sum(x => x.Valor);

    /// <summary>
    /// Soma dos pagamentos com data futura.
    /// </summary>
    public decimal ValorPagamentosPrevistos => Pagamentos.Where(x => x.Data > Hoje).Sum(x => x.Valor);

    /// <summary>
    /// Quanto havia a pagar ou a receber no mês, quando os pagamentos não fecham a conta.
    /// </summary>
    public decimal? ValorAntesDosPagamentos
    {
        get
        {
            var valor = Valor - ValorPago - ValorPagamentosPrevistos;

            var haviaDivida = Math.Sign(valor) == -SinalDoPagamento;

            return Pagamentos.Any() && haviaDivida && Valor != 0 ? valor : null;
        }
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Competencia;
        yield return ContaId;
        yield return Valor;
    }

    // Pagamento é a transação sem finança que abate a dívida. A que aumenta a dívida, como a retirada no cartão, não é.
    private IEnumerable<ApuracaoLancamento> Pagamentos => Lancamentos
        .Where(x => x.Lancamento.Transacao.Financas.Count == 0 && Math.Sign(x.Valor) == SinalDoPagamento);

    // Na conta de débito não há dívida a abater, e nenhum valor tem esse sinal.
    private int? SinalDoPagamento => Conta.TipoContaId switch
    {
        TipoContaEnum.ContaCreditoAPagar => 1,
        TipoContaEnum.ContaCreditoAReceber => -1,
        _ => null
    };
}

/// <summary>
/// Quanto uma finança conta num mês: inteira, em competência; em caixa, só a parte dela num dos lançamentos.
/// </summary>
[Author("Claude Opus 5.6")]
public class ApuracaoFinanca : ValueObject
{
    public required Financa Financa { get; init; }

    /// <summary>
    /// Quanto passou por cada conta, da maior parte para a menor.
    /// </summary>
    public required ICollection<(Conta Conta, decimal Valor)> ValoresPorConta { get; init; }

    /// <summary>
    /// Mês em que ela conta, sempre no dia 1.
    /// </summary>
    public required DateOnly Mes
    {
        get;
        init => field = new DateOnly(value.Year, value.Month, 1);
    }

    /// <summary>
    /// Dia em que ela se realiza: o da transação, em competência; o do lançamento, em caixa.
    /// </summary>
    public required DateOnly Data { get; init; }

    public required decimal Valor { get; init; }

    /// <summary>
    /// Valor inteiro da finança, quando só uma parte dela conta no mês.
    /// </summary>
    public decimal? ValorAntesDoRateio => Financa.Transacao.TemRateio && Valor != Financa.Valor ? Financa.Valor : null;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Financa;
        yield return Mes;
        yield return Data;
        yield return Valor;

        foreach (var valorPorConta in ValoresPorConta)
        {
            yield return valorPorConta;
        }
    }
}

/// <summary>
/// Quanto um lançamento conta num mês: inteiro, em caixa; em competência, só a parte dele nas finanças do mês.
/// </summary>
// Sugestão: ApuracaoFinanca e ApuracaoLancamento são espelhos, com os mesmos campos: um item, como ele se divide, o mês,
// o dia e o valor. Talvez caibam numa classe só, genérica no item (finança ou lançamento) e na divisão (conta ou categoria).
[Author("Claude Opus 5.6")]
public class ApuracaoLancamento : ValueObject
{
    public required Lancamento Lancamento { get; init; }

    /// <summary>
    /// Quanto é de cada categoria e competência, da maior parte para a menor. Fica vazia quando a transação só move dinheiro
    /// entre contas.
    /// </summary>
    public required ICollection<(Categoria Categoria, DateOnly Competencia, decimal Valor)> ValoresPorCategoria { get; init; }

    /// <summary>
    /// Mês em que ele conta, sempre no dia 1.
    /// </summary>
    public required DateOnly Mes
    {
        get;
        init => field = new DateOnly(value.Year, value.Month, 1);
    }

    /// <summary>
    /// Dia em que ele se realiza: o da transação, em competência; o do lançamento, em caixa. Separa o realizado do
    /// previsto. O dia a mostrar é sempre o do lançamento.
    /// </summary>
    public required DateOnly Data { get; init; }

    public required decimal Valor { get; init; }

    /// <summary>
    /// Valor inteiro do lançamento, quando só uma parte dele conta no mês.
    /// </summary>
    public decimal? ValorAntesDoRateio => Lancamento.Transacao.TemRateio && Valor != Lancamento.Valor ? Lancamento.Valor : null;

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Lancamento;
        yield return Mes;
        yield return Data;
        yield return Valor;

        foreach (var valorPorCategoria in ValoresPorCategoria)
        {
            yield return valorPorCategoria;
        }
    }
}
