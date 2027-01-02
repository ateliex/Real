namespace Real.Drivers;

/// <summary>
/// Leva os passos dos registros até a Real.Application.Stateless. O motivo da recusa é nulo se o registro foi aceito.
/// </summary>
public class RegistrosStatelessDriver
{
    private readonly RegistroTransacaoInterface _registroTransacao;

    private readonly ConsultaTransacaoInterface _consultaTransacao;

    private readonly CorrecaoTransacaoInterface _correcaoTransacao;

    private readonly ExclusaoTransacaoInterface _exclusaoTransacao;

    private readonly RegistroPrevisaoInterface _registroPrevisao;

    public RegistrosStatelessDriver(
        RegistroTransacaoInterface registroTransacao,
        ConsultaTransacaoInterface consultaTransacao,
        CorrecaoTransacaoInterface correcaoTransacao,
        ExclusaoTransacaoInterface exclusaoTransacao,
        RegistroPrevisaoInterface registroPrevisao)
    {
        _registroTransacao = registroTransacao;

        _consultaTransacao = consultaTransacao;

        _correcaoTransacao = correcaoTransacao;

        _exclusaoTransacao = exclusaoTransacao;

        _registroPrevisao = registroPrevisao;
    }

    public async Task<(Guid Id, string? Recusa)> RegistraTransacao(TransacaoInputModel transacao)
    {
        var registro = _registroTransacao.RegistraTransacao(transacao);

        var recusa = await ObtemRecusa(registro);

        return recusa is null ? (await registro, null) : (Guid.Empty, recusa);
    }

    public Task<TransacaoDataModel> ConsultaTransacao(Guid id)
    {
        return _consultaTransacao.ConsultaTransacao(id);
    }

    public Task<string?> CorrigeTransacao(Guid id, TransacaoInputModel correcao)
    {
        return ObtemRecusa(_correcaoTransacao.CorrigeTransacao(id, correcao));
    }

    public Task ExcluiTransacao(Guid id)
    {
        return _exclusaoTransacao.ExcluiTransacao(id);
    }

    public Task<string?> RegistraPrevisao(PrevisaoInputModel previsao)
    {
        return ObtemRecusa(_registroPrevisao.RegistraPrevisao(previsao));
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
}
