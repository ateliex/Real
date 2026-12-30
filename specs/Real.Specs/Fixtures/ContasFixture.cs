using Real.Data;

namespace Real.Fixtures;

/// <summary>
/// Monta as contas dos cenários. Como no Seed, só grava os dados, sem validar nada.
/// </summary>
public class ContasFixture
{
    private readonly RealDbContext _db;

    public ContasFixture(RealDbContext db)
    {
        _db = db;
    }

    public void AdicionaContas(IEnumerable<ContaData> contas)
    {
        _db.AddRange(contas.Select(CriaConta));

        _db.SaveChanges();
    }

    public Conta ObtemConta(string nome)
    {
        return _db.Contas.SingleOrDefault(x => x.Nome == nome)
            ?? throw new ArgumentException($"O cenário não tem a conta '{nome}'.");
    }

    private static Conta CriaConta(ContaData conta)
    {
        return new Conta
        {
            Id = Guid.NewGuid(),
            Nome = conta.Nome,
            TipoContaId = TipoDe(conta),
            Ordem = conta.Ordem,
            Ativa = conta.Situacao == SituacaoEnum.Ativa
        };
    }

    private static TipoContaEnum TipoDe(ContaData conta)
    {
        return conta.Tipo switch
        {
            "Débito" => TipoContaEnum.ContaDebito,
            "Crédito a pagar" => TipoContaEnum.ContaCreditoAPagar,
            "Crédito a receber" => TipoContaEnum.ContaCreditoAReceber,
            _ => throw new ArgumentException($"A conta '{conta.Nome}' tem um tipo desconhecido: '{conta.Tipo}'.")
        };
    }
}
