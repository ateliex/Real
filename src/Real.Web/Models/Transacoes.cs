using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Real.Models;

/// <summary>
/// A transação mais comum, com uma finança e um lançamento. A descrição, a data e o valor são os mesmos nas duas partes.
/// </summary>
public class TransacaoSimplesFormModel
{
    [DisplayName("Descrição")]
    [Required(ErrorMessage = "Preencha a descrição.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preencha a data.")]
    public DateOnly? Data { get; set; }

    [DisplayName("Categoria")]
    [Required(ErrorMessage = "Escolha a categoria.")]
    public string? CategoriaId { get; set; }

    [DisplayName("Competência")]
    [Required(ErrorMessage = "Preencha a competência.")]
    public DateOnly? Competencia { get; set; }

    [DisplayName("Conta")]
    [Required(ErrorMessage = "Escolha a conta.")]
    public Guid? ContaId { get; set; }

    [Required(ErrorMessage = "Preencha o valor.")]
    [DisplayFormat(DataFormatString = "{0:#,##0.00######}", ApplyFormatInEditMode = true)]
    public decimal? Valor { get; set; }

    public TransacaoSeparadaFormModel Separa()
    {
        return new TransacaoSeparadaFormModel
        {
            Descricao = Descricao,
            Data = Data,
            Financas =
            [
                new FinancaFormModel { Descricao = Descricao, CategoriaId = CategoriaId, Competencia = Competencia, Valor = Valor }
            ],
            Lancamentos =
            [
                new LancamentoFormModel { ContaId = ContaId, Data = Data, Valor = Valor }
            ]
        };
    }
}

/// <summary>
/// A transação com as finanças e os lançamentos separados, para quando há mais de um ou eles são diferentes.
/// </summary>
public class TransacaoSeparadaFormModel
{
    [DisplayName("Descrição")]
    [Required(ErrorMessage = "Preencha a descrição.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preencha a data.")]
    public DateOnly? Data { get; set; }

    public List<FinancaFormModel> Financas { get; set; } = [];

    public List<LancamentoFormModel> Lancamentos { get; set; } = [];

    /// <summary>
    /// Só vale depois da validação, com tudo preenchido.
    /// </summary>
    public TransacaoInputModel ToInput()
    {
        return new TransacaoInputModel
        {
            Descricao = Descricao!,
            Data = Data!.Value,
            Financas = Financas.Select(x => x.ToInput()).ToList(),
            Lancamentos = Lancamentos.Select(x => x.ToInput()).ToList()
        };
    }

    /// <summary>
    /// Devolve nulo quando os seis campos perderiam alguma coisa do que foi preenchido.
    /// </summary>
    public TransacaoSimplesFormModel? JuntaOrDefault()
    {
        if (Financas.Count != 1 || Lancamentos.Count != 1)
        {
            return null;
        }

        var financa = Financas.Single();

        var lancamento = Lancamentos.Single();

        if (financa.Descricao != Descricao || lancamento.Data != Data || lancamento.Valor != financa.Valor)
        {
            return null;
        }

        return new TransacaoSimplesFormModel
        {
            Descricao = Descricao,
            Data = Data,
            CategoriaId = financa.CategoriaId,
            Competencia = financa.Competencia,
            ContaId = lancamento.ContaId,
            Valor = financa.Valor
        };
    }
}

public class FinancaFormModel
{
    [DisplayName("Descrição")]
    [Required(ErrorMessage = "Preencha a descrição.")]
    public string? Descricao { get; set; }

    [DisplayName("Categoria")]
    [Required(ErrorMessage = "Escolha a categoria.")]
    public string? CategoriaId { get; set; }

    [DisplayName("Competência")]
    [Required(ErrorMessage = "Preencha a competência.")]
    public DateOnly? Competencia { get; set; }

    [Required(ErrorMessage = "Preencha o valor.")]
    [DisplayFormat(DataFormatString = "{0:#,##0.00######}", ApplyFormatInEditMode = true)]
    public decimal? Valor { get; set; }

    public FinancaInputModel ToInput()
    {
        return new FinancaInputModel
        {
            Descricao = Descricao!,
            CategoriaId = CategoriaId!,
            Competencia = Competencia!.Value,
            Valor = Valor!.Value
        };
    }
}

public class LancamentoFormModel
{
    [DisplayName("Conta")]
    [Required(ErrorMessage = "Escolha a conta.")]
    public Guid? ContaId { get; set; }

    [Required(ErrorMessage = "Preencha a data.")]
    public DateOnly? Data { get; set; }

    [Required(ErrorMessage = "Preencha o valor.")]
    [DisplayFormat(DataFormatString = "{0:#,##0.00######}", ApplyFormatInEditMode = true)]
    public decimal? Valor { get; set; }

    public LancamentoInputModel ToInput()
    {
        return new LancamentoInputModel
        {
            ContaId = ContaId!.Value,
            Data = Data!.Value,
            Valor = Valor!.Value
        };
    }
}
