using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Models;

[Author("Claude Opus 5.6")]
public class FinancaDataModel
{
    public Guid Id { get; set; }

    public Guid TransacaoId { get; set; }

    public required string Descricao { get; set; }

    public DateOnly Competencia { get; set; }

    /// <summary>
    /// Dia em que a finança se realiza: o da transação, em competência; o do lançamento, em caixa.
    /// </summary>
    public DateOnly Data { get; set; }

    /// <summary>
    /// Valor que conta no mês. Em caixa, é a parte da finança num dos lançamentos.
    /// </summary>
    public decimal Valor { get; set; }

    public decimal ValorOriginal { get; set; }

    public TipoFinancaEnum TipoFinancaId { get; set; }

    public required CategoriaDataModel Categoria { get; set; }

    public required string CategoriaId { get; set; }
}

public class FinancaComumDataModel : FinancaDataModel
{

}
