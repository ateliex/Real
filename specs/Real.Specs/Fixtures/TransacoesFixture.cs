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

    private readonly Dictionary<string, Transacao> _transacoes = [];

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
        PreparaTransacao(transacao, data, financas);

        _db.Add(ObtemTransacao(transacao));

        _db.SaveChanges();
    }

    // Só em memória, à espera do passo que registra.
    public void PreparaTransacao(string transacao, DateOnly data, IEnumerable<FinancaData> financas)
    {
        _transacoes.Add(transacao, new Transacao
        {
            Descricao = transacao,
            Data = data,
            Financas = financas.Select(x => CriaFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor)).ToList()
        });
    }

    // A transação só preparada não está no DbContext, e o SaveChanges não a grava.
    public void AdicionaLancamentos(string transacao, IEnumerable<LancamentoData> lancamentos)
    {
        foreach (var lancamento in lancamentos)
        {
            ObtemTransacao(transacao).Lancamentos.Add(CriaLancamento(lancamento.Conta, lancamento.Data, lancamento.Valor));
        }

        _db.SaveChanges();
    }

    public Transacao ObtemTransacao(string transacao)
    {
        return _transacoes.TryGetValue(transacao, out var encontrada)
            ? encontrada
            : throw new ArgumentException($"O cenário não tem a transação '{transacao}'.");
    }

    public bool EstaGravada(string transacao)
    {
        return _db.Transacoes.Any(x => x.Descricao == transacao);
    }

    private Financa CriaFinanca(string descricao, string nomeCategoria, DateOnly competencia, decimal valor)
    {
        var categoria = _categoriasFixture.ObtemCategoria(nomeCategoria);

        return new Financa
        {
            Descricao = descricao,
            Competencia = competencia,
            Valor = valor,
            TipoFinancaId = categoria.AplicaReceita ? TipoFinancaEnum.Receita : TipoFinancaEnum.Despesa,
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
