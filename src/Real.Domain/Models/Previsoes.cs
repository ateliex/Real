using System.DomainModel;

namespace Real.Models;

/// <summary>
/// Diz quanto se espera gastar ou receber na categoria no mês, sem dizer o dia nem a conta.
/// </summary>
[Author("Claude Opus 5.6")]
public class Previsao : Entity
{
    public Guid Id { get; set; }

    /// <summary>
    /// Mês da previsão, sempre no dia 1.
    /// </summary>
    public required DateOnly Mes
    {
        get;
        set => field = new DateOnly(value.Year, value.Month, 1);
    }

    public required decimal Valor { get; set; }

    public required TipoFinancaEnum TipoFinancaId { get; set; }

    public Categoria Categoria { get; set; } = null!;

    public required string CategoriaId { get; set; }

    /// <summary>
    /// O que ainda falta gastar ou receber. É zero se a previsão estourou ou se o mês encerrou.
    /// </summary>
    /// <param name="valorConsumido">Soma das finanças da categoria com competência no mês, realizadas ou não.</param>
    public decimal CalculaRestante(decimal valorConsumido, DateOnly hoje)
    {
        return EstaAberta(valorConsumido, hoje) ? Valor - valorConsumido : 0;
    }

    /// <summary>
    /// O que passou da previsão ou, com sinal negativo, o que faltou para chegar a ela. É zero enquanto a previsão não
    /// estoura e o mês não encerra.
    /// </summary>
    /// <param name="valorConsumido">Soma das finanças da categoria com competência no mês, realizadas ou não.</param>
    public decimal CalculaExcedente(decimal valorConsumido, DateOnly hoje)
    {
        return EstaAberta(valorConsumido, hoje) ? 0 : CalculaDiferenca(valorConsumido);
    }

    // Vale até estourar ou até o último dia do mês.
    private bool EstaAberta(decimal valorConsumido, DateOnly hoje)
    {
        return CalculaDiferenca(valorConsumido) <= 0 && hoje < Mes.AddMonths(1);
    }

    // Positiva quando passa do previsto, seja despesa ou receita.
    private decimal CalculaDiferenca(decimal valorConsumido)
    {
        return TipoFinancaId == TipoFinancaEnum.Receita
            ? valorConsumido - Valor
            : Valor - valorConsumido;
    }
}
