using Microsoft.Playwright;
using TechTalk.SpecFlow;
using BoDi;
using Microsoft.Extensions.Configuration;

namespace BoydRewardAutomation;

[Binding]
public class Hooks
{
    private readonly IObjectContainer _container;

    public Hooks(IObjectContainer container)
    {
        _container = container;
    }

    /// <summary>
    /// Runs before each scenario to initialize Playwright and the Chrome browser.
    /// </summary>
    [BeforeScenario]
    public async Task RegisterPlaywrightObjects()
    {
        // Initialize Playwright
        var playwright = await Playwright.CreateAsync();

        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
            Channel = "chrome"
        });

        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        // Build configuration from appsettings.json and environment variables
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        string? url = configuration["SiteSettings:BaseUrl"];

        if (!string.IsNullOrWhiteSpace(url))
        {
            await page.GotoAsync(url);
            await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded); // Wait for the initial page to load
        }
        
        // Register the instances in the BoDi container for Dependency Injection into Step Definitions
        _container.RegisterInstanceAs(playwright);
        _container.RegisterInstanceAs(browser);
        _container.RegisterInstanceAs(context);
        _container.RegisterInstanceAs(page);
        _container.RegisterInstanceAs<IConfiguration>(configuration);
    }


    /// <summary>
    /// Runs after each scenario to ensure the browser is closed and resources are released.
    /// </summary>
    [AfterScenario]
    public async Task TearDown()
    {
        var browser = _container.Resolve<IBrowser>();

        if (browser != null)
        {
            await browser.CloseAsync();
        }
    }

    /// <summary>
    /// Reads the site URL from the .env file.
    /// </summary>
    /// <returns>The URL string if found, otherwise null.</returns>
    private string? GetUrlFromEnv()
    {
        string envPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env");
        if (File.Exists(envPath))
        {
            string? envLine = File.ReadAllLines(envPath)
                .FirstOrDefault(l => l.Contains("siteBoydRewardURL"));

            return envLine?.Split(new[] { '=', ' ' }, 2).Last().Trim();
        }
        return null;
    }
}
