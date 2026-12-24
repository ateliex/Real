using Real.Models;

namespace Real.Mappers;

public static class ContaMapper
{
    public static ContaDataModel ToModel(this Conta conta)
    {
        return new ContaDataModel
        {
            Id = conta.Id,
            Nome = conta.Nome,
            TipoContaId = conta.TipoContaId,
            Ordem = conta.Ordem,
            Ativa = conta.Ativa,
            Pessoa = conta.Pessoa
        };
    }
}
