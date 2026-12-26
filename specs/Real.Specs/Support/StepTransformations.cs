namespace Real.Support;

/// <summary>
/// Traduz para o domínio os termos que os cenários usam nas frases.
/// </summary>
[Binding]
public class StepTransformations
{
    [StepArgumentTransformation(@"(\w+) de (\d{4})", Name = "mes")]
    public static DateOnly ToMonth(string month, int year)
    {
        return new DateOnly(year, DateTime.ParseExact(month, "MMMM", null).Month, 1);
    }

    [StepArgumentTransformation("(competência|caixa)", Name = "regime")]
    public static RegimeApuracaoEnum ToRegime(string regime)
    {
        return regime == "caixa" ? RegimeApuracaoEnum.Caixa : RegimeApuracaoEnum.Competencia;
    }

    [StepArgumentTransformation(@"(\d{2})/(\d{4})", Name = "competencia")]
    public static DateOnly ToCompetencia(int month, int year)
    {
        return new DateOnly(year, month, 1);
    }

    [StepArgumentTransformation("(.+)", Name = "motivo")]
    public static string ToMotivo(string motivo)
    {
        return motivo;
    }
}
