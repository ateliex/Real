namespace Real.Support;

/// <summary>
/// Diz que dia é hoje no cenário. Sem o passo "que hoje é", vale o dia padrão, e nunca a data da máquina.
/// </summary>
public class ScenarioClock
{
    public static readonly DateTime DefaultToday = new(2025, 2, 15);

    public DateTime Today { get; set; } = DefaultToday;
}
