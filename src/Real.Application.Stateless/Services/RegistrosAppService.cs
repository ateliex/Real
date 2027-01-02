using Real.Mappers;
using Real.Models;
using Real.Repositories;

namespace Real.Services;

[Author("Claude Opus 5.6")]
public class RegistrosAppService :
    RegistroTransacaoInterface,
    ConsultaTransacaoInterface,
    CorrecaoTransacaoInterface,
    ExclusaoTransacaoInterface,
    RegistroPrevisaoInterface
{
    private readonly RegistroService _registroService;

    private readonly TransacoesRepositoryInterface _transacoesRepository;

    public RegistrosAppService(RegistroService registroService, TransacoesRepositoryInterface transacoesRepository)
    {
        _registroService = registroService;

        _transacoesRepository = transacoesRepository;
    }

    public async Task<Guid> RegistraTransacao(TransacaoInputModel input)
    {
        var transacao = input.ToEntity();

        await _registroService.RegistrarTransacao(transacao);

        return transacao.Id;
    }

    public async Task<TransacaoDataModel> ConsultaTransacao(Guid id)
    {
        var transacao = await _transacoesRepository.ObtemTransacao(id);

        return transacao.ToModel();
    }

    public async Task CorrigeTransacao(Guid id, TransacaoInputModel input)
    {
        var transacao = await _transacoesRepository.ObtemTransacao(id);

        input.ApplyTo(transacao);

        await _registroService.CorrigirTransacao(transacao);
    }

    public async Task ExcluiTransacao(Guid id)
    {
        var transacao = await _transacoesRepository.ObtemTransacao(id);

        await _transacoesRepository.Exclui(transacao);
    }

    public async Task RegistraPrevisao(PrevisaoInputModel input)
    {
        await _registroService.RegistrarPrevisao(input.ToEntity());
    }
}
