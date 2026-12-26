using Reqnroll.Assist;

namespace Real.Support;

/// <summary>
/// Lê meses das tabelas, como 02/2025. O Reqnroll não converte DateOnly.
/// </summary>
[Binding]
public class MonthValueRetriever : IValueRetriever
{
    [BeforeTestRun]
    public static void Register()
    {
        Service.Instance.ValueRetrievers.Register(new MonthValueRetriever());
    }

    public bool CanRetrieve(KeyValuePair<string, string> cell, Type targetType, Type propertyType)
    {
        return propertyType == typeof(DateOnly);
    }

    public object Retrieve(KeyValuePair<string, string> cell, Type targetType, Type propertyType)
    {
        return DateOnly.ParseExact(cell.Value, "MM/yyyy");
    }
}
