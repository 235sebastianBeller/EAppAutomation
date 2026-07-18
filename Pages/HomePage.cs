using System.Threading.Tasks;
using Microsoft.Playwright;

namespace EaAppAutomationTesting.Pages
{
    public class HomePage
    {
        private IPage page;

        public HomePage(IPage page)
        {
            this.page = page;
        }

        private ILocator logoutButton() => page.Locator("button:has-text('Logout')");
        private ILocator loginInputNav() => page.Locator("text=Login");
        private ILocator signUpInputNav() => page.Locator("text=Register");
        private ILocator employeesNavLink() => page.Locator(".ea-navbar a[href='/Employee']");
        private ILocator dashboardNavLink() => page.Locator(".ea-navbar a[href='/Home/Dashboard']");
        private ILocator aboutNavLink() => page.Locator(".ea-navbar a[href='/Home/About']");

        public async Task clickEmployeesNavLink()
            => await this.employeesNavLink().ClickAsync();

        public async Task clickDashboardNavLink()
            => await this.dashboardNavLink().ClickAsync();

        public async Task clickAboutNavLink()
            => await this.aboutNavLink().ClickAsync();

        public async Task clickRegisterNavLink()
            => await this.signUpInputNav().ClickAsync();

        public async Task clickLogInInputNav()
        {
            var response = await page.RunAndWaitForResponseAsync(async () =>
            {
                await this.loginInputNav().ClickAsync();
            }, x => x.Status == 200 && x.Request.Method == "GET");
            await page.WaitForURLAsync("**/Account/Login");
        }

        public async Task clickLogOutButton()
            => await this.logoutButton().ClickAsync();

        public async Task verifySignUpInput()
            => await Assertions.Expect(this.signUpInputNav()).ToBeVisibleAsync();
    }
}
