using Reqnroll.Assist.Attributes;

namespace Real.Models;

public class ApuracaoCategoriasOutput
{
    public decimal Receitas { get; set; }

    public decimal Despesas { get; set; }

    public decimal Saldo { get; set; }

    public decimal Acumulado { get; set; }

    public decimal Total { get; set; }

    public required ICollection<ApuracaoCategoriaOutput> Categorias { get; set; }
}

public class ApuracaoCategoriaOutput
{
    public required string Categoria { get; set; }

    public required string Mes { get; set; }

    public decimal Previsto { get; set; }

    public decimal Realizado { get; set; }

    public decimal TransacoesPrevistas { get; set; }

    public decimal Restante { get; set; }

    public decimal Excedente { get; set; }

    public decimal Valor { get; set; }
}

public class ApuracaoContasOutput
{
    public decimal CreditosAReceber { get; set; }

    public decimal CreditosAPagar { get; set; }

    public decimal Saldo { get; set; }

    public decimal Debitos { get; set; }

    [TableAliases(@"Saldo \+ Débitos")]
    public decimal SaldoComDebitos { get; set; }

    public decimal SemConta { get; set; }

    public decimal Acumulado { get; set; }

    public decimal Total { get; set; }

    public required ICollection<ApuracaoContaOutput> Contas { get; set; }
}

public class ApuracaoContaOutput
{
    public required string Conta { get; set; }

    public decimal Realizado { get; set; }

    public decimal TransacoesPrevistas { get; set; }

    public decimal Valor { get; set; }
}
