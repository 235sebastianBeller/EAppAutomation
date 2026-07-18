using System;
using EaAppAutomationTesting.Hooks;
using EaAppAutomationTesting.Pages;
using TechTalk.SpecFlow;

namespace EaAppAutomationTesting.StepDefinitions
{
    [Binding]
    public class RegisterStepDefinitions
    {
        private readonly HomePage homePage;
        private readonly RegisterPage registerPage;
        private readonly LoginPage loginPage;
        private string registeredUserName;

        public RegisterStepDefinitions()
        {
            this.homePage = new HomePage(PlaywrightHooks.Driver.Page);
            this.registerPage = new RegisterPage(PlaywrightHooks.Driver.Page);
            this.loginPage = new LoginPage(PlaywrightHooks.Driver.Page);
        }

        private static string GenerateUniqueUserName()
            => "AutoUser" + Guid.NewGuid().ToString("N").Substring(0, 8);

        [Given(@"I click on the Register link")]
        public async Task GivenIClickOnTheRegisterLink()
        {
            await homePage.clickRegisterNavLink();
        }

        [When(@"I register a new account with a unique username")]
        public async Task WhenIRegisterANewAccountWithAUniqueUsername()
        {
            registeredUserName = GenerateUniqueUserName();
            string email = registeredUserName.ToLowerInvariant() + "@example.com";
            await registerPage.register(registeredUserName, email, "Automation.12345", "Automation.12345");
        }

        [When(@"I fill the registration form with mismatched passwords")]
        public async Task WhenIFillTheRegistrationFormWithMismatchedPasswords()
        {
            string userName = GenerateUniqueUserName();
            string email = userName.ToLowerInvariant() + "@example.com";
            await registerPage.register(userName, email, "Automation.12345", "Different.98765");
        }

        [Then(@"I should see the welcome message for the newly registered user")]
        public async Task ThenIShouldSeeTheWelcomeMessageForTheNewlyRegisteredUser()
        {
            await loginPage.verifyWelcomeMessage($"Hello {registeredUserName}!");
        }

        [Then(@"I should see a registration validation error")]
        public async Task ThenIShouldSeeARegistrationValidationError()
        {
            await registerPage.verifyValidationErrorIsVisible();
        }
    }
}
