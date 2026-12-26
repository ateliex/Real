namespace Real.Infrastructure;

/// <summary>
/// O banco foi criado por migrations que não existem mais. Acontece enquanto elas são refeitas a cada mudança do modelo.
/// </summary>
public class OutdatedDatabaseException : Exception
{
    public OutdatedDatabaseException(string dataSource)
        : base("O banco foi criado por uma versão anterior do Real e não pode ser atualizado. "
            + "Guarde uma cópia, se precisar, e apague-o: outro será criado na próxima abertura. "
            + $"Ele está em: {dataSource}")
    {

    }
}
