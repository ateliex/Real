using Real.Models;

namespace Real.Repositories;

[Author("Claude Opus 5.6")]
public interface TransacoesRepositoryInterface
{
    /// <summary>
    /// Consulta as transações que contam em algum mês, do de início até o anterior ao de fim. Cada uma vem inteira, com
    /// todas as finanças e todos os lançamentos, para que possa ser rateada.
    /// </summary>
    Task<ICollection<Transacao>> ConsultaTransacoes(DateOnly inicio, DateOnly fim, RegimeApuracaoEnum regimeApuracaoId);

    /// <summary>
    /// Soma o que as finanças contam antes do mês. Em caixa, ficam de fora as transações sem finança.
    /// </summary>
    Task<decimal> ObtemValorDasFinancasAntesDe(DateOnly mes, RegimeApuracaoEnum regimeApuracaoId);

    /// <summary>
    /// Soma o que os lançamentos contam antes do mês. Em competência, ficam de fora as transações sem lançamento.
    /// </summary>
    Task<decimal> ObtemValorDosLancamentosAntesDe(DateOnly mes, RegimeApuracaoEnum regimeApuracaoId);

    /// <summary>
    /// Obtém a transação inteira, com todas as finanças e todos os lançamentos.
    /// </summary>
    Task<Transacao> ObtemTransacao(Guid id);

    Task<Transacao?> ObtemTransacaoOrDefault(Guid id);

    Task Adiciona(Transacao transacao);

    /// <summary>
    /// Só grava se a transação ainda estiver na Version que ela traz. Senão, lança EntityConcurrencyException.
    /// </summary>
    Task Atualiza(Transacao transacao);

    /// <summary>
    /// Apaga a transação inteira, com todas as finanças e todos os lançamentos.
    /// </summary>
    Task Exclui(Transacao transacao);
}
