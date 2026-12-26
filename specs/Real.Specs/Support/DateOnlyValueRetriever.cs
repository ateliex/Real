using Reqnroll.Assist;

namespace Real.Support;

/// <summary>
/// Lê das tabelas os meses, como 02/2025, e os dias, como 10/02/2025. O Reqnroll não converte DateOnly.
/// </summary>
[Binding]
public class DateOnlyValueRetriever : IValueRetriever
{
    [BeforeTestRun]
    public static void Register()
    {
        Service.Instance.ValueRetrievers.Register(new DateOnlyValueRetriever());
    }

    public bool CanRetrieve(KeyValuePair<string, string> cell, Type targetType, Type propertyType)
    {
        return propertyType == typeof(DateOnly);
    }

    public object Retrieve(KeyValuePair<string, string> cell, Type targetType, Type propertyType)
    {
        return DateOnly.ParseExact(cell.Value, ["MM/yyyy", "dd/MM/yyyy"]);
    }
}
