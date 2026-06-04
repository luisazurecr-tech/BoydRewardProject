using Microsoft.Playwright;
using TechTalk.SpecFlow;
using Microsoft.Extensions.Configuration;
using BoydRewardAutomation.pages;
using System.Threading.Tasks;

namespace BoydRewardAutomation.StepsDefinitions;

[Binding]
public class CommonSteps
{
    private readonly IPage _page;
    private readonly IConfiguration _configuration;
    private readonly CommonPage _commonPage;

    public CommonSteps(IPage page, IConfiguration configuration, CommonPage commonPage)
    {
        _page = page;
        _configuration = configuration;
        _commonPage = commonPage;
    }

    [Given(@"the user is redirected to page ""([^""]*)""")]
    public async Task ThenTheUserShouldBeRedirectedToPage(string pageName)
    {
        await Microsoft.Playwright.Assertions.Expect(_page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(pageName));
    }

    [Then(@"^the user clicks on text ""([^""|]+)(?:\|([^""]+))?""(?:\s+at index\s+""?(\d+)""?)?$")]
    public async Task ThenTheUserClicksOnText(string enSelector, string? extra, string? index)
    {
        int resolvedIndex = !string.IsNullOrEmpty(index) ? int.Parse(index) - 1 : 0;

        await _commonPage.ClickElementByTextType(enSelector, resolvedIndex, "exact");
    }

    [Then(@"the user enter text ""([^""]*)"" in element with attribute ""([^""]*)"" equal to ""([^""]*)""")]
    public async Task ThenTheUserEnterTextInElement(string inputText, string tagName, string tagValue)
    {
        await _commonPage.EnterTextIntoElement(tagName, tagValue, inputText);
    }

    [Then(@"the user clicks on element with attribute ""([^""]*)"" equal to ""([^""]*)""")]
    public async Task ThenTheUserClicksOnElementWithAttribute(string tagName, string tagValue)
    {
        await _commonPage.ClickOnElementByAttributeValue(tagName, tagValue);
    }
}