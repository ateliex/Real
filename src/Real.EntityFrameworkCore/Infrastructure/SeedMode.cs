using Microsoft.Extensions.Configuration;

namespace Real.Infrastructure;

/// <summary>
/// Transações gravadas num banco novo, escolhidas pela chave Seed da configuração.
/// </summary>
public enum SeedMode
{
    /// <summary>
    /// Dados fictícios, para demonstração.
    /// </summary>
    Cenario1,

    /// <summary>
    /// Dados do SeedData.Cenarios.cs, que fica fora do Git. Sem esse arquivo, o banco começa sem transações.
    /// </summary>
    Cenario2
}

public static class SeedModeExtensions
{
    // Sem a chave, vale o Cenario2: os dados fictícios só entram quando alguém pede.
    public static SeedMode GetSeedMode(this IConfiguration configuration)
    {
        return configuration["Seed"] is { Length: > 0 } seed ? Enum.Parse<SeedMode>(seed) : SeedMode.Cenario2;
    }
}
