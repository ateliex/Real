using Real.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Repositories;

public interface ContasRepositoryInterface
{
    Task<ICollection<Conta>> ObtemContas();

    Task<Conta> ObtemConta(string nome);

    Task<Conta> ObtemConta(Guid id);

    Task<decimal> ObtemApuracao(Conta conta, DateOnly competencia);

    Task<Apuracao> ObtemApuracaoOrDefault(Conta conta, DateOnly competencia);

    Task Adiciona(Conta conta);

    Task Adiciona(Apuracao apuracao);

    Task Atualiza(Conta conta);
}
