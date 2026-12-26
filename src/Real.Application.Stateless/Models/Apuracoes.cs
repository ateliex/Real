namespace Real.Models;

public interface ApuracaoInterface
{
    Task<ApuracaoCategoriasDataModel> ApurarCategoriasDoAno(int ano, RegimeApuracaoEnum regimeApuracaoId);

    Task<ApuracaoCategoriasDataModel> ApurarCategoriasDoMes(DateOnly competencia, RegimeApuracaoEnum regimeApuracaoId);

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

    public decimal ValorPrevisto { get; set; }

    public decimal ValorRealizado { get; set; }

    public decimal ValorRestante { get; set; }

    public decimal ValorExcedente { get; set; }

    public ICollection<FinancaDataModel> Financas { get; set; }
}

public class ApuracaoContasDataModel
{
    public DateOnly Competencia { get; set; }

    public decimal ValorCreditosAReceber { get; set; }

    public decimal ValorCreditosAPagar { get; set; }

    public decimal ValorSaldo { get; set; }

    public decimal ValorDebitos { get; set; }

    public decimal ValorSaldoComDebitos { get; set; }

    public decimal ValorAcumuladoAnterior { get; set; }

    public decimal ValorAcumulado { get; set; }

    public required ICollection<ApuracaoContaDataModel> CreditosAReceber { get; set; }

    public required ICollection<ApuracaoContaDataModel> CreditosAPagar { get; set; }

    public required ICollection<ApuracaoContaDataModel> Debitos { get; set; }
}

public class ApuracaoContaDataModel
{
    public required ContaDataModel Conta { get; set; }

    public Guid ContaId { get; set; }

    public decimal Valor { get; set; }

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