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

    public TransacaoInputModel PreencheCorrecao(Transacao transacao, TransacaoData correcao)
    {
        var input = PreencheTransacao(correcao);

        CasaFinancas(input.Financas, transacao);

        CasaLancamentos(input.Lancamentos, transacao);

        return input;
    }

    // Os lançamentos ficam como estão, até que o cenário os preencha.
    public TransacaoInputModel PreencheCorrecao(Transacao transacao, IEnumerable<FinancaData> financas)
    {
        var input = PreencheTransacao(transacao.Descricao, transacao.Data, financas);

        CasaFinancas(input.Financas, transacao);

        input.Lancamentos = transacao.Lancamentos.Select(CopiaLancamento).ToList();

        return input;
    }

    public ICollection<LancamentoInputModel> PreencheLancamentosDaCorrecao(Transacao transacao, IEnumerable<LancamentoData> lancamentos)
    {
        var input = PreencheLancamentos(lancamentos);

        CasaLancamentos(input, transacao);

        return input;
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

    // Como no formulário: cada linha é preenchida por cima da que já existia, e só a que passa delas é nova.
    private static void CasaFinancas(IEnumerable<FinancaInputModel> financas, Transacao transacao)
    {
        foreach (var (financa, existente) in financas.Zip(transacao.Financas))
        {
            financa.Id = existente.Id;
        }
    }

    private static void CasaLancamentos(IEnumerable<LancamentoInputModel> lancamentos, Transacao transacao)
    {
        foreach (var (lancamento, existente) in lancamentos.Zip(transacao.Lancamentos))
        {
            lancamento.Id = existente.Id;
        }
    }

    private static LancamentoInputModel CopiaLancamento(Lancamento lancamento)
    {
        return new LancamentoInputModel
        {
            Id = lancamento.Id,
            Descricao = lancamento.Descricao,
            Data = lancamento.Data,
            Valor = lancamento.Valor,
            ContaId = lancamento.ContaId
        };
    }
}
