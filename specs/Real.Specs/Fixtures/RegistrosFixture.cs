namespace Real.Fixtures;

/// <summary>
/// Preenche o que vai ser registrado, como faz o usuário. Não grava nada.
/// </summary>
public class RegistrosFixture
{
    private readonly CategoriasFixture _categoriasFixture;

    private readonly ContasFixture _contasFixture;

    public RegistrosFixture(CategoriasFixture categoriasFixture, ContasFixture contasFixture)
    {
        _categoriasFixture = categoriasFixture;

        _contasFixture = contasFixture;
    }

    public TransacaoInputModel PreencheTransacao(TransacaoData transacao)
    {
        return new TransacaoInputModel
        {
            Descricao = transacao.Descricao,
            Data = transacao.Data,
            Financas = [PreencheFinanca(transacao.Descricao, transacao.Categoria, transacao.Competencia, transacao.Valor)],
            Lancamentos = [PreencheLancamento(transacao.Conta, transacao.Data, transacao.Valor)]
        };
    }

    public TransacaoInputModel PreencheTransacao(string transacao, DateOnly data, IEnumerable<FinancaData> financas)
    {
        return new TransacaoInputModel
        {
            Descricao = transacao,
            Data = data,
            Financas = financas.Select(x => PreencheFinanca(x.Descricao, x.Categoria, x.Competencia, x.Valor)).ToList(),
            Lancamentos = []
        };
    }

    public ICollection<LancamentoInputModel> PreencheLancamentos(IEnumerable<LancamentoData> lancamentos)
    {
        return lancamentos.Select(x => PreencheLancamento(x.Conta, x.Data, x.Valor)).ToList();
    }

    // O input ainda exige o tipo, que é o da categoria.
    public PrevisaoInputModel PreenchePrevisao(string nomeCategoria, DateOnly mes, decimal valor)
    {
        var categoria = _categoriasFixture.ObtemCategoria(nomeCategoria);

        return new PrevisaoInputModel
        {
            Mes = mes,
            Valor = valor,
            TipoFinancaId = categoria.ObtemTipoFinanca(valor),
            CategoriaId = categoria.Id!
        };
    }

    private FinancaInputModel PreencheFinanca(string descricao, string categoria, DateOnly competencia, decimal valor)
    {
        return new FinancaInputModel
        {
            Descricao = descricao,
            Competencia = competencia,
            Valor = valor,
            CategoriaId = _categoriasFixture.ObtemCategoria(categoria).Id!
        };
    }

    private LancamentoInputModel PreencheLancamento(string conta, DateOnly data, decimal valor)
    {
        return new LancamentoInputModel
        {
            Data = data,
            Valor = valor,
            ContaId = _contasFixture.ObtemConta(conta).Id
        };
    }
}
