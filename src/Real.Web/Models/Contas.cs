using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Real.Models;

public class ApuracaoFinancasPorContaModel
{
    public int Id { get; set; }

    [DisplayName("Competência")]
    [DisplayFormat(DataFormatString = "{0:y}")]
    public DateOnly Competencia { get; set; }

    [DisplayName("Status")]
    public StatusApuracaoEnum? StatusId { get; set; }

    [DisplayName("Créditos a Receber")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorCreditosAReceberTotal { get; set; }

    [DisplayName("Créditos a Pagar")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorCreditosAPagarTotal { get; set; }

    [DisplayName("Saldo")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorSaldoTotal { get; set; }

    [DisplayName("Débitos")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorDebitosTotal { get; set; }

    [DisplayName("Saldo + Débitos")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorSaldoComDebitosTotal { get; set; }

    [DisplayName("Sem Conta")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorSemContaTotal { get; set; }

    [DisplayName("Acumulado")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorAcumuladoAnterior { get; set; }

    [DisplayName("Total")]
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorAcumuladoTotal { get; set; }

    [MinLength(3)]
    [MaxLength(255)]
    [DisplayName("Observação")]
    public string? Observacao { get; set; }
}

public class ContaApuradaModel
{
    public required Guid ContaId { get; set; }

    public required string ContaNome { get; set; }

    public TipoContaEnum? TipoContaId { get; set; }

    public int? Ordem { get; set; }

    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal Valor { get; set; }

    /// <summary>
    /// O que já foi pago ou recebido, sem o sinal.
    /// </summary>
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorPago { get; set; }

    /// <summary>
    /// Pagamentos ou recebimentos com data futura, sem o sinal.
    /// </summary>
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal ValorPagamentosPrevistos { get; set; }

    /// <summary>
    /// Quanto havia a pagar ou a receber, sem o sinal. Só vem quando os pagamentos não fecham a conta.
    /// </summary>
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal? ValorAntesDosPagamentos { get; set; }

    public string? Pessoa { get; set; }

    public ICollection<LancamentoPorContaModel> Lancamentos { get; set; } = new HashSet<LancamentoPorContaModel>();
}

public class LancamentoPorContaModel
{
    public Guid LancamentoId { get; set; }

    public Guid TransacaoId { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MMM}")]
    public DateOnly Data { get; set; }

    public required string Descricao { get; set; }

    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal Valor { get; set; }

    /// <summary>
    /// Valor inteiro do lançamento, quando só uma parte dele conta no mês.
    /// </summary>
    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal? ValorAntesDoRateio { get; set; }

    public bool EhRecorrente { get; set; }

    /// <summary>
    /// Quanto do lançamento foi de cada categoria e competência.
    /// </summary>
    public ICollection<CategoriaPorLancamentoModel> Categorias { get; set; } = new HashSet<CategoriaPorLancamentoModel>();
}

public class CategoriaPorLancamentoModel
{
    public required string Nome { get; set; }

    public string? BiIcon { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/yyyy}")]
    public DateOnly Competencia { get; set; }

    [DisplayFormat(DataFormatString = "{0:n}")]
    public decimal Valor { get; set; }
}
