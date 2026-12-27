namespace Real.Models;

public interface ApuracaoInterface
{
    [Author("Claude Opus 5.6")]
    Task<ApuracaoCategoriasDataModel> ApurarCategoriasDoAno(int ano, RegimeApuracaoEnum regimeApuracaoId);

    Task<ApuracaoCategoriasDataModel> ApurarCategoriasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId);

    [Author("Claude Opus 5.6")]
    Task<ApuracaoContasDataModel> ApurarContasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId);
}

public class ApuracaoCategoriasDataModel
{
    public DateOnly Competencia { get; set; }

    public decimal ValorReceitas { get; set; }

    public decimal ValorDespesas { get; set; }

    public decimal ValorSaldo { get; set; }

    public decimal ValorAcumuladoAnterior { get; set; }

    public decimal ValorAcumulado { get; set; }

    public required ICollection<ApuracaoCategoriaDataModel> Receitas { get; set; }

    public required ICollection<ApuracaoCategoriaDataModel> Despesas { get; set; }
}

public class ApuracaoCategoriaDataModel
{
    public DateOnly Competencia { get; set; }

    public required CategoriaDataModel Categoria { get; set; }

    public required string CategoriaId { get; set; }

    public decimal Valor { get; set; }

    [Author("Claude Opus 5.6")]
    public decimal ValorPrevisto { get; set; }

    [Author("Claude Opus 5.6")]
    public decimal ValorRealizado { get; set; }

    [Author("Claude Opus 5.6")]
    public decimal ValorTransacoesPrevistas { get; set; }

    [Author("Claude Opus 5.6")]
    public decimal ValorRestante { get; set; }

    [Author("Claude Opus 5.6")]
    public decimal ValorExcedente { get; set; }

    [Author("Claude Opus 5.6")]
    public bool TemPrevisao { get; set; }

    /// <summary>
    /// Gastou até o previsto ou recebeu pelo menos o previsto.
    /// </summary>
    [Author("Claude Opus 5.6")]
    public bool EstaDentroPrevisto { get; set; }

    /// <summary>
    /// Tem finança ou previsão no mês, mesmo que o valor seja zero.
    /// </summary>
    [Author("Claude Opus 5.6")]
    public bool TemMovimento { get; set; }

    public required ICollection<FinancaDataModel> Financas { get; set; }
}

[Author("Claude Opus 5.6")]
public class ApuracaoContasDataModel
{
    public DateOnly Competencia { get; set; }

    public decimal ValorCreditosAReceber { get; set; }

    public decimal ValorCreditosAPagar { get; set; }

    public decimal ValorSaldo { get; set; }

    public decimal ValorDebitos { get; set; }

    public decimal ValorSaldoComDebitos { get; set; }

    public decimal ValorSemConta { get; set; }

    public decimal ValorAcumuladoAnterior { get; set; }

    public decimal ValorAcumulado { get; set; }

    public required ICollection<ApuracaoContaDataModel> CreditosAReceber { get; set; }

    public required ICollection<ApuracaoContaDataModel> CreditosAPagar { get; set; }

    public required ICollection<ApuracaoContaDataModel> Debitos { get; set; }

    /// <summary>
    /// Categorias em que ainda resta previsão.
    /// </summary>
    public required ICollection<ApuracaoCategoriaDataModel> SemConta { get; set; }
}

[Author("Claude Opus 5.6")]
public class ApuracaoContaDataModel
{
    public required ContaDataModel Conta { get; set; }

    public Guid ContaId { get; set; }

    public decimal Valor { get; set; }

    public decimal ValorRealizado { get; set; }

    public decimal ValorTransacoesPrevistas { get; set; }

    /// <summary>
    /// O que já foi pago de uma conta a pagar ou recebido de uma conta a receber.
    /// </summary>
    public decimal ValorPago { get; set; }

    /// <summary>
    /// Soma dos pagamentos com data futura.
    /// </summary>
    public decimal ValorPagamentosPrevistos { get; set; }

    /// <summary>
    /// Quanto havia a pagar ou a receber no mês, quando os pagamentos não fecham a conta.
    /// </summary>
    public decimal? ValorAntesDosPagamentos { get; set; }

    public required ICollection<LancamentoDataModel> Lancamentos { get; set; }
}

public interface ConsultaApuracoesInterface
{
    Task<ICollection<ApuracaoDataModel>> ConsultaApuracoes();
    
    Task<ApuracaoDataModel> ConsultaApuracao(DateOnly competencia);
}

public class ApuracaoDataModel
{
    public DateOnly Competencia { get; set; }

    public StatusApuracaoEnum? StatusId { get; set; }

    public decimal? ValorPorCompetencia { get; set; }

    public decimal? ValorPorData { get; set; }

    public string? Observacao { get; set; }
}

public interface ExclusaoApuracaoInterface
{
    Task ExcluiApuracao(DateOnly competencia);
}