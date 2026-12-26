namespace Real.Drivers;

/// <summary>
/// Leva os passos dos registros até a Real.Application.Stateless. Devolve o motivo da recusa, ou nulo se foi aceito.
/// </summary>
public class RegistrosStatelessDriver
{
    private readonly RegistroTransacaoInterface _registroTransacao;

    private readonly RegistroPrevisaoInterface _registroPrevisao;

    public RegistrosStatelessDriver(RegistroTransacaoInterface registroTransacao, RegistroPrevisaoInterface registroPrevisao)
    {
        _registroTransacao = registroTransacao;

        _registroPrevisao = registroPrevisao;
    }

    public Task<string?> RegistraTransacao(Transacao transacao)
    {
        return ObtemRecusa(_registroTransacao.RegistraTransacao(Converte(transacao)));
    }

    public Task<string?> RegistraPrevisao(Previsao previsao)
    {
        return ObtemRecusa(_registroPrevisao.RegistraPrevisao(Converte(previsao)));
    }

    private static async Task<string?> ObtemRecusa(Task registro)
    {
        try
        {
            await registro;

            return null;
        }
        catch (RegistroRecusadoException recusa)
        {
            return recusa.Message;
        }
    }

    private static TransacaoInputModel Converte(Transacao transacao)
    {
        return new TransacaoInputModel
        {
            Descricao = transacao.Descricao,
            Data = transacao.Data,
            Financas = transacao.Financas.Select(Converte).ToList(),
            Lancamentos = transacao.Lancamentos.Select(Converte).ToList()
        };
    }

    private static FinancaInputModel Converte(Financa financa)
    {
        return new FinancaInputModel
        {
            Descricao = financa.Descricao,
            Competencia = financa.Competencia,
            Valor = financa.Valor,
            TipoFinancaId = financa.TipoFinancaId,
            CategoriaId = financa.CategoriaId
        };
    }

    private static LancamentoInputModel Converte(Lancamento lancamento)
    {
        return new LancamentoInputModel
        {
            Descricao = lancamento.Descricao,
            Data = lancamento.Data,
            Valor = lancamento.Valor,
            ContaId = lancamento.ContaId
        };
    }

    private static PrevisaoInputModel Converte(Previsao previsao)
    {
        return new PrevisaoInputModel
        {
            Mes = previsao.Mes,
            Valor = previsao.Valor,
            TipoFinancaId = previsao.TipoFinancaId,
            CategoriaId = previsao.CategoriaId
        };
    }
}
