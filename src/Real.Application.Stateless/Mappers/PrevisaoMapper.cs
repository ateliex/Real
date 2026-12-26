using Real.Models;

namespace Real.Mappers;

[Author("Claude Opus 5.6")]
public static class PrevisaoMapper
{
    public static Previsao ToEntity(this PrevisaoInputModel input)
    {
        return new Previsao
        {
            Mes = input.Mes,
            Valor = input.Valor,
            TipoFinancaId = input.TipoFinancaId,
            CategoriaId = input.CategoriaId
        };
    }
}
