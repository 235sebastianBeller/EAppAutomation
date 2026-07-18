using System.Threading.Tasks;
using Microsoft.Playwright;

namespace EaAppAutomationTesting.Pages
{
    public class RegisterPage
    {
        private IPage page;

        public RegisterPage(IPage page)
        {
            this.page = page;
        }

        private ILocator txtUserName() => page.Locator("#UserName");
        private ILocator txtEmail() => page.Locator("#Email");
        private ILocator txtPassword() => page.Locator("#Password");
        private ILocator txtConfirmPassword() => page.Locator("#ConfirmPassword");
        private ILocator registerButton() => page.Locator("button.btn-register");
        private ILocator validationSummary() => page.Locator(".validation-summary-errors, .field-validation-error");

        public async Task fillUserName(string username)
            => await this.txtUserName().FillAsync(username);

        public async Task fillEmail(string email)
            => await this.txtEmail().FillAsync(email);

        public async Task fillPassword(string password)
            => await this.txtPassword().FillAsync(password);

        public async Task fillConfirmPassword(string confirmPassword)
            => await this.txtConfirmPassword().FillAsync(confirmPassword);

        public async Task clickRegisterButton()
            => await this.registerButton().ClickAsync();

        public async Task register(string username, string email, string password, string confirmPassword)
        {
            await this.fillUserName(username);
            await this.fillEmail(email);
            await this.fillPassword(password);
            await this.fillConfirmPassword(confirmPassword);
            await this.clickRegisterButton();
        }

        public async Task verifyValidationErrorIsVisible()
            => await Assertions.Expect(this.validationSummary().First).ToBeVisibleAsync();
    }
}
