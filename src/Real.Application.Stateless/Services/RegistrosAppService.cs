using Real.Mappers;
using Real.Models;

namespace Real.Services;

[Author("Claude Opus 5.6")]
public class RegistrosAppService :
    RegistroTransacaoInterface,
    RegistroPrevisaoInterface
{
    private readonly RegistroService _registroService;

    public RegistrosAppService(RegistroService registroService)
    {
        _registroService = registroService;
    }

    public async Task RegistraTransacao(TransacaoInputModel input)
    {
        await _registroService.RegistrarTransacao(input.ToEntity());
    }

    public async Task RegistraPrevisao(PrevisaoInputModel input)
    {
        await _registroService.RegistrarPrevisao(input.ToEntity());
    }
}
