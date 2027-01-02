using Real.Repositories;

namespace Real.Models;

/// <summary>
/// Grava o que o usuário registra ou corrige, ou recusa, dizendo o motivo.
/// </summary>
[Author("Claude Opus 5.6")]
public class RegistroService
{
    private readonly TransacoesRepositoryInterface _transacoesRepository;

    private readonly PrevisoesRepositoryInterface _previsoesRepository;

    private readonly CategoriasRepositoryInterface _categoriasRepository;

    public RegistroService(
        TransacoesRepositoryInterface transacoesRepository,
        PrevisoesRepositoryInterface previsoesRepository,
        CategoriasRepositoryInterface categoriasRepository)
    {
        _transacoesRepository = transacoesRepository;

        _previsoesRepository = previsoesRepository;

        _categoriasRepository = categoriasRepository;
    }

    public async Task RegistrarTransacao(Transacao transacao)
    {
        RecusaSeDiverge(transacao);

        await DefineTipos(transacao.Financas);

        await _transacoesRepository.Adiciona(transacao);
    }

    /// <summary>
    /// Recebe a transação já mudada. Enquanto ela muda, pode não fechar; ao gravar, tem de fechar.
    /// </summary>
    public async Task CorrigirTransacao(Transacao transacao)
    {
        RecusaSeDiverge(transacao);

        await DefineTipos(transacao.Financas);

        await _transacoesRepository.Atualiza(transacao);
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

    private static void RecusaSeDiverge(Transacao transacao)
    {
        var divergencia = transacao.ObtemDivergencia();

        if (divergencia is not null)
        {
            throw new RegistroRecusadoException(divergencia.Motivo);
        }
    }

    // Quem registra não informa o tipo: quem diz é a categoria.
    private async Task DefineTipos(IEnumerable<Financa> financas)
    {
        foreach (var financa in financas)
        {
            var categoria = await _categoriasRepository.ObtemCategoria(financa.CategoriaId);

            financa.TipoFinancaId = categoria.ObtemTipoFinanca(financa.Valor);
        }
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
