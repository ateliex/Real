using Real.Repositories;

namespace Real.Models;

/// <summary>
/// Grava o que o usuário registra, ou recusa, dizendo o motivo.
/// </summary>
[Author("Claude Opus 5.6")]
public class RegistroService
{
    private readonly TransacoesRepositoryInterface _transacoesRepository;

    private readonly PrevisoesRepositoryInterface _previsoesRepository;

    public RegistroService(
        TransacoesRepositoryInterface transacoesRepository,
        PrevisoesRepositoryInterface previsoesRepository)
    {
        _transacoesRepository = transacoesRepository;

        _previsoesRepository = previsoesRepository;
    }

    public async Task RegistrarTransacao(Transacao transacao)
    {
        var divergencia = transacao.ObtemDivergencia();

        if (divergencia is not null)
        {
            throw new RegistroRecusadoException(divergencia.Motivo);
        }

        await _transacoesRepository.Adiciona(transacao);
    }

    public async Task RegistrarPrevisao(Previsao previsao)
    {
        var existente = await _previsoesRepository.ObtemPrevisaoOrDefault(previsao.CategoriaId, previsao.Mes);

        if (existente is not null)
        {
            var mes = previsao.Mes.ToString("MM'/'yyyy");

            throw new RegistroRecusadoException($"'{existente.Categoria.Nome}' já tem uma previsão em {mes}");
        }

        await _previsoesRepository.Adiciona(previsao);
    }
}

[Author("Claude Opus 5.6")]
public class RegistroRecusadoException : ApplicationException
{
    public RegistroRecusadoException(string motivo)
        : base(motivo)
    {

    }
}
