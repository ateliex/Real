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

    // Enquanto o domínio não tem a transação, ela é só um nome com as suas finanças.
    private readonly Dictionary<string, ICollection<Financa>> _transacoes = [];

    public TransacoesFixture(RealDbContext db, CategoriasFixture categoriasFixture, ContasFixture contasFixture)
    {
        _db = db;

        _categoriasFixture = categoriasFixture;

        _contasFixture = contasFixture;
    }

    public void AdicionaTransacoes(IEnumerable<TransacaoData> transacoes)
    {
        _db.AddRange(transacoes.Select(x =>
        {
            var financa = CriaFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor);

            financa.ContaId = _contasFixture.ObtemConta(x.Conta).Id;
            financa.Data = x.Data;

            return financa;
        }));

        _db.SaveChanges();
    }

    public void AdicionaTransacao(string transacao, IEnumerable<FinancaData> financas)
    {
        _transacoes.Add(transacao, financas.Select(x => CriaFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor)).ToList());

        _db.AddRange(_transacoes[transacao]);

        _db.SaveChanges();
    }

    public void AdicionaLancamentos(string transacao, IEnumerable<LancamentoData> lancamentos)
    {
        var financas = FinancasDe(transacao);

        LigaAoPrimeiroLancamento(financas, lancamentos.First());

        // Com um lançamento só, a própria finança faz o papel dele.
        if (financas.Count == 0 || lancamentos.Count() > 1)
        {
            AdicionaMovimentos(transacao, financas, lancamentos);
        }

        _db.SaveChanges();
    }

    // A finança guarda uma conta só: fica com a do primeiro lançamento.
    private void LigaAoPrimeiroLancamento(ICollection<Financa> financas, LancamentoData lancamento)
    {
        foreach (var financa in financas)
        {
            financa.ContaId = _contasFixture.ObtemConta(lancamento.Conta).Id;
            financa.Data = lancamento.Data;
        }
    }

    private void AdicionaMovimentos(string descricao, ICollection<Financa> financas, IEnumerable<LancamentoData> lancamentos)
    {
        if (financas.Count > 1)
        {
            throw new NotSupportedException("O domínio ainda não guarda várias finanças com vários lançamentos.");
        }

        var financa = financas.SingleOrDefault();

        if (financa is not null)
        {
            financa.TipoRegistroId = TipoRegistroEnum.DeCompetencia;
        }

        _db.AddRange(lancamentos.Select((x, i) => new Movimento
        {
            Id = Guid.NewGuid(),
            Numero = i + 1,
            Descricao = descricao,
            FinancaId = financa?.Id,
            ContaId = _contasFixture.ObtemConta(x.Conta).Id,
            Data = x.Data,
            Valor = x.Valor
        }));
    }

    private Financa CriaFinanca(string descricao, string nomeCategoria, DateOnly competencia, decimal valor)
    {
        var categoria = _categoriasFixture.ObtemCategoria(nomeCategoria);

        return new Financa
        {
            Id = Guid.NewGuid(),
            Descricao = descricao,
            CategoriaId = categoria.Id,
            TipoFinancaId = categoria.AplicaReceita ? TipoFinancaEnum.Receita : TipoFinancaEnum.Despesa,
            Competencia = competencia,
            Valor = valor
        };
    }

    private ICollection<Financa> FinancasDe(string transacao)
    {
        return _transacoes.TryGetValue(transacao, out var financas)
            ? financas
            : throw new ArgumentException($"O cenário não tem a transação '{transacao}'.");
    }
}
