using System.Globalization;
using System.Text;

namespace Real.Support;

/// <summary>
/// Lê as tabelas dos cenários. Uma coluna desconhecida é erro, para não virar um valor vazio em silêncio.
/// </summary>
public static class DataTableExtensions
{
    public static IEnumerable<T> CreateItemsOf<T>(this DataTable table)
    {
        EnsureKnownColumnsFor<T>(table);

        return table.CreateSet<T>();
    }

    // O Reqnroll tem a opção VerifyAllColumnsBound, mas ela recusa colunas com acento.
    private static void EnsureKnownColumnsFor<T>(DataTable table)
    {
        var properties = typeof(T).GetProperties().Select(x => x.Name);

        var unknownColumns = table.Header.Where(x => !properties.Contains(RemoveAccents(x))).ToList();

        if (unknownColumns.Count > 0)
        {
            throw new ArgumentException($"A tabela tem colunas desconhecidas: {string.Join(", ", unknownColumns)}.");
        }
    }

    private static string RemoveAccents(string text)
    {
        return string.Concat(text
            .Normalize(NormalizationForm.FormD)
            .Where(x => CharUnicodeInfo.GetUnicodeCategory(x) != UnicodeCategory.NonSpacingMark));
    }
}
