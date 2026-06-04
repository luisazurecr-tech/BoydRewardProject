using Microsoft.Playwright;
using TechTalk.SpecFlow;
using Microsoft.Extensions.Configuration;
using BoydRewardAutomation.pages;
using System.Threading.Tasks;

namespace BoydRewardAutomation.StepsDefinitions;

[Binding]
public class LoginSteps
{
    private readonly LoginPage _loginPage;

    public LoginSteps(LoginPage loginPage)
    {
        _loginPage = loginPage;
    }

    [When(@"the user enters valid credentials")]
    public async Task WhenTheUserEntersValidCredentials()
    {
        await _loginPage.EnterCredential();
    }
}