namespace Real.Drivers;

/// <summary>
/// Leva os passos das consultas até a Real.Application.Stateless.
/// </summary>
public class ConsultasStatelessDriver
{
    private readonly ConsultaContasInterface _consultaContas;

    private readonly ConsultaCategoriasInterface _consultaCategorias;

    public ConsultasStatelessDriver(
        ConsultaContasInterface consultaContas,
        ConsultaCategoriasInterface consultaCategorias)
    {
        _consultaContas = consultaContas;

        _consultaCategorias = consultaCategorias;
    }

    public async Task<ICollection<string>> ConsultaContas()
    {
        return (await _consultaContas.ConsultaContas()).Select(x => x.Nome).ToList();
    }

    public async Task<ICollection<string>> ConsultaCategorias()
    {
        return (await _consultaCategorias.ConsultaCategorias()).Select(x => x.Nome!).ToList();
    }
}
