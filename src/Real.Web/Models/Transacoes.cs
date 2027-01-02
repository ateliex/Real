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

    public Guid? FinancaId { get; set; }

    public Guid? LancamentoId { get; set; }

    public string? LancamentoDescricao { get; set; }

    public TransacaoSeparadaFormModel Separa()
    {
        return new TransacaoSeparadaFormModel
        {
            Descricao = Descricao,
            Data = Data,
            Financas =
            [
                new FinancaFormModel
                {
                    Id = FinancaId,
                    Descricao = Descricao,
                    CategoriaId = CategoriaId,
                    Competencia = Competencia,
                    Valor = Valor
                }
            ],
            Lancamentos =
            [
                new LancamentoFormModel
                {
                    Id = LancamentoId,
                    Descricao = LancamentoDescricao,
                    ContaId = ContaId,
                    Data = Data,
                    Valor = Valor
                }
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

    public static TransacaoSeparadaFormModel MapFrom(TransacaoDataModel transacao)
    {
        return new TransacaoSeparadaFormModel
        {
            Descricao = transacao.Descricao,
            Data = transacao.Data,
            Financas = transacao.Financas.Select(FinancaFormModel.MapFrom).ToList(),
            Lancamentos = transacao.Lancamentos.Select(LancamentoFormModel.MapFrom).ToList()
        };
    }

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
            Valor = financa.Valor,
            FinancaId = financa.Id,
            LancamentoId = lancamento.Id,
            LancamentoDescricao = lancamento.Descricao
        };
    }
}

public class FinancaFormModel
{
    public Guid? Id { get; set; }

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

    public static FinancaFormModel MapFrom(TransacaoFinancaDataModel financa)
    {
        return new FinancaFormModel
        {
            Id = financa.Id,
            Descricao = financa.Descricao,
            CategoriaId = financa.CategoriaId,
            Competencia = financa.Competencia,
            Valor = financa.Valor
        };
    }

    public FinancaInputModel ToInput()
    {
        return new FinancaInputModel
        {
            Id = Id,
            Descricao = Descricao!,
            CategoriaId = CategoriaId!,
            Competencia = Competencia!.Value,
            Valor = Valor!.Value
        };
    }
}

public class LancamentoFormModel
{
    public Guid? Id { get; set; }

    /// <summary>
    /// Costuma ser o número da parcela. O formulário não mostra, mas devolve, para que ela não se perca.
    /// </summary>
    public string? Descricao { get; set; }

    [DisplayName("Conta")]
    [Required(ErrorMessage = "Escolha a conta.")]
    public Guid? ContaId { get; set; }

    [Required(ErrorMessage = "Preencha a data.")]
    public DateOnly? Data { get; set; }

    [Required(ErrorMessage = "Preencha o valor.")]
    [DisplayFormat(DataFormatString = "{0:#,##0.00######}", ApplyFormatInEditMode = true)]
    public decimal? Valor { get; set; }

    public static LancamentoFormModel MapFrom(TransacaoLancamentoDataModel lancamento)
    {
        return new LancamentoFormModel
        {
            Id = lancamento.Id,
            Descricao = lancamento.Descricao,
            ContaId = lancamento.ContaId,
            Data = lancamento.Data,
            Valor = lancamento.Valor
        };
    }

    public LancamentoInputModel ToInput()
    {
        return new LancamentoInputModel
        {
            Id = Id,
            Descricao = Descricao,
            ContaId = ContaId!.Value,
            Data = Data!.Value,
            Valor = Valor!.Value
        };
    }
}
