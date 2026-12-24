namespace Real.Infrastructure;

/// <summary>
/// Banco usado pelo aplicativo, escolhido pela chave Database da configuração.
/// </summary>
public enum DatabaseMode
{
    /// <summary>
    /// SQLite.
    /// </summary>
    Local,

    /// <summary>
    /// SQL Server.
    /// </summary>
    Server
}
