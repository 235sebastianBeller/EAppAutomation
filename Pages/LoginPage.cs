using System.Threading.Tasks;
using Microsoft.Playwright;

namespace EaAppAutomationTesting.Pages
{
    public class LoginPage
    {
        private IPage page;

        public LoginPage(IPage page)
        {
            this.page = page;
        }

        private ILocator txtUserName() => page.Locator("#UserName");
        private ILocator txtPassword() => page.Locator("#Password");
        private ILocator txtWelcomeMessage() => page.Locator("a[title='Manage']");
        private ILocator loginButton() => page.Locator("button.btn-signin");
        private ILocator validationSummary() => page.Locator(".validation-summary-errors");

        public async Task fillUserName(string username)
            => await this.txtUserName().FillAsync(username);

        public async Task fillPassword(string password)
            => await this.txtPassword().FillAsync(password);

        public async Task clickLogInButton()
            => await this.loginButton().ClickAsync();

        public async Task login(string username, string password)
        {
            await this.fillUserName(username);
            await this.fillPassword(password);
            await this.clickLogInButton();
        }

        public async Task verifyWelcomeMessage(string message)
            => await Assertions.Expect(this.txtWelcomeMessage()).ToHaveTextAsync(message);

        public async Task verifyInvalidLoginMessage(string message)
            => await Assertions.Expect(this.validationSummary()).ToContainTextAsync(message);
    }
}
