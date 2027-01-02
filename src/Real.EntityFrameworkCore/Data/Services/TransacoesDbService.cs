using Microsoft.EntityFrameworkCore;
using Real.Models;
using Real.Repositories;
using System.DomainModel;

namespace Real.Data.Services;

/// <summary>
/// Vale para o SQLite e para o SQL Server.
/// </summary>
public class TransacoesDbService : TransacoesRepositoryInterface
{
    private readonly RealDbContext _db;

    public TransacoesDbService(RealDbContext db)
    {
        _db = db;
    }

    public async Task<ICollection<Transacao>> ConsultaTransacoes(DateOnly inicio, DateOnly fim, RegimeApuracaoEnum regimeApuracaoId)
    {
        var query = regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => TransacoesInteiras.Where(x => x.Financas.Any(y => y.Competencia >= inicio && y.Competencia < fim)),
            RegimeApuracaoEnum.Caixa => TransacoesInteiras.Where(x => x.Lancamentos.Any(y => y.Data >= inicio && y.Data < fim)),
            _ => throw new NotImplementedException()
        };

        return await query.ToListAsync();
    }

    public async Task<decimal> ObtemValorDasFinancasAntesDe(DateOnly mes, RegimeApuracaoEnum regimeApuracaoId)
    {
        return regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => await FinancasAntesDe(mes).SumAsync(x => x.Valor),
            RegimeApuracaoEnum.Caixa => await LancamentosAntesDe(mes).Where(x => x.Transacao.Financas.Any()).SumAsync(x => x.Valor),
            _ => throw new NotImplementedException()
        };
    }

    public async Task<decimal> ObtemValorDosLancamentosAntesDe(DateOnly mes, RegimeApuracaoEnum regimeApuracaoId)
    {
        return regimeApuracaoId switch
        {
            RegimeApuracaoEnum.Competencia => await FinancasAntesDe(mes).Where(x => x.Transacao.Lancamentos.Any()).SumAsync(x => x.Valor),
            RegimeApuracaoEnum.Caixa => await LancamentosAntesDe(mes).SumAsync(x => x.Valor),
            _ => throw new NotImplementedException()
        };
    }

    public async Task<Transacao> ObtemTransacao(Guid id)
    {
        var transacao = await ObtemTransacaoOrDefault(id);

        if (transacao == default)
        {
            throw new EntityNotFoundException<Transacao>($"Id '{id}'");
        }

        return transacao;
    }

    public async Task<Transacao?> ObtemTransacaoOrDefault(Guid id)
    {
        return await TransacoesInteiras.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task Adiciona(Transacao transacao)
    {
        _db.Transacoes.Add(transacao);

        await _db.SaveChangesAsync();
    }

    public async Task Atualiza(Transacao transacao)
    {
        // É esta Version que o banco confere, no mesmo comando que grava.
        _db.Entry(transacao).Property(x => x.Version).OriginalValue = transacao.Version;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new EntityConcurrencyException<Transacao>($"Id '{transacao.Id}'", exception);
        }
    }

    // As finanças e os lançamentos saem junto, pela exclusão em cascata.
    public async Task Exclui(Transacao transacao)
    {
        _db.Transacoes.Remove(transacao);

        await _db.SaveChangesAsync();
    }

    private IQueryable<Transacao> TransacoesInteiras => _db.Transacoes
        .Include(x => x.Financas).ThenInclude(x => x.Categoria)
        .Include(x => x.Lancamentos).ThenInclude(x => x.Conta)
        .AsSplitQuery();

    private IQueryable<Financa> FinancasAntesDe(DateOnly mes)
    {
        return _db.Financas.Where(x => x.Competencia < mes);
    }

    private IQueryable<Lancamento> LancamentosAntesDe(DateOnly mes)
    {
        return _db.Lancamentos.Where(x => x.Data < mes);
    }
}
