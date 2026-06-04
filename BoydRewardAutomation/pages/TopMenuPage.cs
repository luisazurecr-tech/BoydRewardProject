using Microsoft.Playwright;
using Microsoft.Extensions.Configuration;

namespace BoydRewardAutomation.pages
{
    public class TopMenuPage
    {
        private readonly IPage _page;
        private readonly IConfiguration _configuration;

        public TopMenuPage(IPage page, IConfiguration configuration)
        {
            _page = page;
            _configuration = configuration;
        }

        public async Task ClickMenuOption(string menuOption)
        {
            await _page.Locator($"//*[contains(@title,'{menuOption}')]").ClickAsync();
        }
    }
}