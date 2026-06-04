using Microsoft.Playwright;
using Microsoft.Extensions.Configuration;

namespace BoydRewardAutomation.pages
{
    public class CommonPage
    {
        private readonly IPage _page;
        private readonly IConfiguration _configuration;

        public CommonPage(IPage page, IConfiguration configuration)
        {
            _page = page;
            _configuration = configuration;
        }

        public async Task ClickElementByTextType(string enSelector, int index = 0, string matchType = "exact")
        {
            string baseXPath = matchType == "contains" 
                ? $"//*[contains(text(), '{enSelector}')]" 
                : $"//*[text()='{enSelector}']";

            var locator = _page.Locator(baseXPath).Nth(index);
            
            await locator.ClickAsync();
        }

        public async Task EnterTextIntoElement(string tagName, string tagValue, string inputText)
        {
            string baseXPath = $"//*[@{tagName}= '{tagValue}']";
            await _page.Locator(baseXPath).FillAsync(inputText);
        }

        public async Task ClickOnElementByAttributeValue(string tagName, string tagValue)
        {
            string baseXPath = $"//*[@{tagName}='{tagValue}']";
            await _page.Locator(baseXPath).ClickAsync();
        }
    }
}