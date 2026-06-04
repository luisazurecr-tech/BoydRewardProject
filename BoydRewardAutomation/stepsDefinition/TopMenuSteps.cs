using Microsoft.Playwright;
using TechTalk.SpecFlow;
using Microsoft.Extensions.Configuration;
using BoydRewardAutomation.pages;
using System.Threading.Tasks;

namespace BoydRewardAutomation.StepsDefinitions;

[Binding]
public class TopMenuSteps
{
    private readonly IPage _page;
    private readonly IConfiguration _configuration;
    private readonly TopMenuPage _topMenuPage;

    public TopMenuSteps(IPage page, IConfiguration configuration, TopMenuPage topMenuPage)
    {
        _page = page;
        _configuration = configuration;
        _topMenuPage = topMenuPage;
    }

    [Then(@"the user click on top menu option ""([^""]*)""")]
    public async Task ThenTheUserShouldBeRedirectedToPage(string pageName)
    {
        await _topMenuPage.ClickMenuOption(pageName);
    }
}