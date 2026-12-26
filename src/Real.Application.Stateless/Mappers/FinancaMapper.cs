using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class FinancaMapper
{
    public static FinancaDataModel ToModel(this ApuracaoFinanca apuracaoFinanca)
    {
        var financa = apuracaoFinanca.Financa;

        return new FinancaDataModel
        {
            Id = financa.Id,
            TransacaoId = financa.TransacaoId,
            Descricao = financa.Descricao,
            Competencia = financa.Competencia,
            Data = apuracaoFinanca.Data,
            Valor = apuracaoFinanca.Valor,
            ValorOriginal = financa.Valor,
            TipoFinancaId = financa.TipoFinancaId,
            CategoriaId = financa.CategoriaId,
            Categoria = financa.Categoria.ToModel()
        };
    }
}
