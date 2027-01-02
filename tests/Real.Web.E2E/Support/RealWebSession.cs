using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Real.Data;

namespace Real.Support;

/// <summary>
/// Sobe a aplicação Web e abre as páginas dela no Edge instalado no Windows, sem baixar os navegadores do Playwright.
/// </summary>
public sealed class RealWebSession : IAsyncDisposable
{
    private readonly RealWebFactory _web;

    private readonly Uri _address;

    private readonly IPlaywright _playwright;

    private readonly IBrowser _browser;

    private RealWebSession(RealWebFactory web, Uri address, IPlaywright playwright, IBrowser browser)
    {
        _web = web;

        _address = address;

        _playwright = playwright;

        _browser = browser;
    }

    public static async Task<RealWebSession> Start()
    {
        var web = new RealWebFactory();

        var address = web.Start();

        var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge" });

        return new RealWebSession(web, address, playwright, browser);
    }

    public Task<IPage> OpenPage()
    {
        return _browser.NewPageAsync(new BrowserNewPageOptions { BaseURL = _address.ToString(), Locale = "pt-BR" });
    }

    /// <summary>
    /// Mexe direto no banco, para o que as páginas não fazem nem mostram.
    /// </summary>
    public T UseDatabase<T>(Func<RealDbContext, T> use)
    {
        using var scope = _web.Services.CreateScope();

        return use(scope.ServiceProvider.GetRequiredService<RealDbContext>());
    }

    public async ValueTask DisposeAsync()
    {
        await _browser.CloseAsync();

        _playwright.Dispose();

        await _web.DisposeAsync();
    }
}

public static class PageExtensions
{
    /// <summary>
    /// Os erros vão entrando na lista enquanto a página é usada.
    /// </summary>
    public static List<string> CollectErrors(this IPage page)
    {
        var errors = new List<string>();

        page.PageError += (_, error) => errors.Add($"JavaScript: {error}");

        page.Console += (_, message) =>
        {
            if (message.Type == "error")
            {
                errors.Add($"Console: {message.Text}");
            }
        };

        page.Response += (_, response) =>
        {
            if (response.Status >= 400)
            {
                errors.Add($"HTTP {response.Status}: {response.Url}");
            }
        };

        return errors;
    }

    /// <summary>
    /// Lê o texto de cada elemento, também dos que estão recolhidos, com um espaço só entre as palavras.
    /// </summary>
    public static async Task<List<string>> ReadTexts(this ILocator locator)
    {
        var texts = await locator.AllTextContentsAsync();

        return texts
            .Select(x => string.Join(" ", x.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)))
            .ToList();
    }
}
