using System.Threading.Tasks;
using EaAppAutomationTesting.Hooks;
using EaAppAutomationTesting.Pages;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace EaAppAutomationTesting.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly LoginPage loginPage;
        private readonly HomePage homePage;

        public LoginStepDefinitions()
        {
            loginPage = new LoginPage(PlaywrightHooks.Driver.Page);
            homePage = new HomePage(PlaywrightHooks.Driver.Page);
        }

        [Given(@"I navigate to application")]
        public async Task GivenINavigateToApplication()
        {
            await PlaywrightHooks.Driver.Page.GotoAsync("http://eaapp.somee.com");
        }

        [Given(@"I click login link")]
        public async Task GivenIClickLoginLink()
        {
            await homePage.clickLogInInputNav();
        }

        [Given(@"I enter following login details")]
        public async Task GivenIEnterFollowingLoginDetails(Table table)
        {
            dynamic data = table.CreateDynamicInstance();
            await loginPage.fillUserName(data.UserName);
            await loginPage.fillPassword(data.Password);
        }

        [When(@"I press the Log In button"), Given(@"I press the Log In button")]
        public async Task WhenIPressTheLogInButton()
        {
            await loginPage.clickLogInButton();
        }

        [Then(@"I should see the following message ""([^""]*)""")]
        public async Task ThenIShouldSeeTheFollowingWelcomeMessage(string message)
        {
            await loginPage.verifyWelcomeMessage(message);
        }

        [Then(@"I should see the following login error ""([^""]*)""")]
        public async Task ThenIShouldSeeTheFollowingLoginError(string message)
        {
            await loginPage.verifyInvalidLoginMessage(message);
        }
    }
}
