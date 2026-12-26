using Microsoft.EntityFrameworkCore;
using Real.Models;
using Real.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Real.Data.Services;

public class ContasSqlServerService : ContasRepositoryInterface
{
    private readonly RealDbContext _db;

    public ContasSqlServerService(
        RealDbContext db)
    {
        _db = db;
    }

    public async Task<ICollection<Conta>> ObtemContas()
    {
        var contas = await _db.Contas
            .ToListAsync();

        return contas;
    }

    public Task<Conta> ObtemConta(string nome)
    {
        throw new NotImplementedException();
    }

    public Task<Conta> ObtemConta(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> ObtemApuracao(Conta conta, DateOnly competencia)
    {
        throw new NotImplementedException();
    }

    public Task<Apuracao> ObtemApuracaoOrDefault(Conta conta, DateOnly competencia)
    {
        throw new NotImplementedException();
    }

    public Task Adiciona(Conta conta)
    {
        throw new NotImplementedException();
    }

    public Task Adiciona(Apuracao apuracao)
    {
        throw new NotImplementedException();
    }

    public Task Atualiza(Conta conta)
    {
        throw new NotImplementedException();
    }
}
