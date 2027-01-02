using Microsoft.EntityFrameworkCore;
using Real.Data;

namespace Real.Fixtures;

/// <summary>
/// Monta as transações dos cenários, com finanças e lançamentos. Como no Seed, só grava os dados, sem validar nada.
/// </summary>
public class TransacoesFixture
{
    private readonly RealDbContext _db;

    private readonly CategoriasFixture _categoriasFixture;

    private readonly ContasFixture _contasFixture;

    public TransacoesFixture(RealDbContext db, CategoriasFixture categoriasFixture, ContasFixture contasFixture)
    {
        _db = db;

        _categoriasFixture = categoriasFixture;

        _contasFixture = contasFixture;
    }

    public void AdicionaTransacoes(IEnumerable<TransacaoData> transacoes)
    {
        _db.AddRange(transacoes.Select(x => new Transacao
        {
            Descricao = x.Descricao,
            Data = x.Data,
            Financas = [CriaFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor)],
            Lancamentos = [CriaLancamento(x.Conta, x.Data, x.Valor)]
        }));

        _db.SaveChanges();
    }

    public void AdicionaTransacao(string transacao, DateOnly data, IEnumerable<FinancaData> financas)
    {
        _db.Add(new Transacao
        {
            Descricao = transacao,
            Data = data,
            Financas = financas.Select(x => CriaFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor)).ToList()
        });

        _db.SaveChanges();
    }

    public void AdicionaLancamentos(string transacao, IEnumerable<LancamentoData> lancamentos)
    {
        var existente = ObtemTransacao(transacao);

        foreach (var lancamento in lancamentos)
        {
            existente.Lancamentos.Add(CriaLancamento(lancamento.Conta, lancamento.Data, lancamento.Valor));
        }

        _db.SaveChanges();
    }

    public void AdicionaExtrato(string transacao, string texto)
    {
        ObtemTransacao(transacao).Lancamentos.Single().ExtratoDescricao = texto;

        _db.SaveChanges();
    }

    // A linha da própria transação não muda, só as das partes: é a mudança mais fácil de passar despercebida.
    public void CorrigeNesseMeioTempo(Guid transacaoId)
    {
        var transacao = _db.Transacoes.Find(transacaoId)!;

        transacao.Financas.Single().Valor -= 10;

        transacao.Lancamentos.Single().Valor -= 10;

        _db.SaveChanges();
    }

    // Vai direto ao banco, para que o cenário ainda saiba qual era a transação.
    public void ExcluiNesseMeioTempo(Guid transacaoId)
    {
        _db.Transacoes.Where(x => x.Id == transacaoId).ExecuteDelete();
    }

    // Devolve a transação como o cenário a montou, mesmo depois que a aplicação mexeu no banco.
    public Transacao ObtemTransacao(string descricao)
    {
        return _db.Transacoes.Local.SingleOrDefault(x => x.Descricao == descricao)
            ?? throw new ArgumentException($"O cenário não tem a transação '{descricao}'.");
    }

    // Lê do banco, porque a aplicação não mostra o extrato.
    public string? ObtemExtrato(Guid transacaoId)
    {
        return _db.Lancamentos.Where(x => x.TransacaoId == transacaoId).Select(x => x.ExtratoDescricao).Single();
    }

    public bool EstaGravada(string transacao)
    {
        return _db.Transacoes.Any(x => x.Descricao == transacao);
    }

    // As finanças e os lançamentos poderiam sobrar mesmo sem a transação.
    public bool RestaAlgo(Guid transacaoId)
    {
        return _db.Transacoes.Any(x => x.Id == transacaoId)
            || _db.Financas.Any(x => x.TransacaoId == transacaoId)
            || _db.Lancamentos.Any(x => x.TransacaoId == transacaoId);
    }

    private Financa CriaFinanca(string descricao, string nomeCategoria, DateOnly competencia, decimal valor)
    {
        var categoria = _categoriasFixture.ObtemCategoria(nomeCategoria);

        return new Financa
        {
            Descricao = descricao,
            Competencia = competencia,
            Valor = valor,
            TipoFinancaId = categoria.ObtemTipoFinanca(valor),
            CategoriaId = categoria.Id!
        };
    }

    private Lancamento CriaLancamento(string nomeConta, DateOnly data, decimal valor)
    {
        return new Lancamento
        {
            Data = data,
            Valor = valor,
            ContaId = _contasFixture.ObtemConta(nomeConta).Id
        };
    }
}
