namespace Real.Models;

/// <summary>
/// Reúne as divergências das transações gravadas, sem corrigir nem recusar nada.
/// </summary>
[Author("Claude Opus 5.6")]
public class ConferenciaService
{
    public ICollection<DivergenciaTransacao> ConferirTransacoes(IEnumerable<Transacao> transacoes)
    {
        return transacoes
            .Select(x => x.ObtemDivergencia())
            .OfType<DivergenciaTransacao>()
            .ToList();
    }
}
