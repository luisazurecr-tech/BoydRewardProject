using Microsoft.Playwright;
using Microsoft.Extensions.Configuration;

namespace BoydRewardAutomation.pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly IConfiguration _configuration;

        public LoginPage(IPage page, IConfiguration configuration)
        {
            _page = page;
            _configuration = configuration;
        }

        public async Task EnterCredential()
        {
            var username = _configuration["Login:Username"];
            var password = _configuration["Login:Password"];

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException("Login credentials (Username or Password) are not configured.");
            }

            await _page.FillAsync("#userLogin", username);
            await _page.FillAsync("#userPassword", password);
            await _page.ClickAsync("button[data-cy='LoginRequest']");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle); // Wait for navigation after login
        }
    }
}