using System.Threading.Tasks;
using EaAppAutomationTesting.Hooks;
using EaAppAutomationTesting.Pages;
using TechTalk.SpecFlow;

namespace EaAppAutomationTesting.StepDefinitions
{
    [Binding]
    public class DisplayEmployeesStepDefinitions
    {
        private readonly EmployeeListPage employeesPage;

        public DisplayEmployeesStepDefinitions()
        {
            this.employeesPage = new EmployeeListPage(PlaywrightHooks.Driver.Page);
        }

        [When(@"I click on the Employees navigation link"), Given(@"I click on the Employees navigation link")]
        public async Task WhenIClickOnTheEmployeesNavigationLink()
        {
            await employeesPage.clickOnEmployeeListLink();
        }

        [Then(@"I should see the list of employees")]
        public async Task ThenIShouldSeeTheListOfEmployees()
        {
            await employeesPage.verifyEmployeeRowCount(PlaywrightHooks.Employees.Count);
            await employeesPage.verifyEmployeeList(PlaywrightHooks.Employees);
        }

        [When(@"I search the list of matches for ""([^""]*)"""), Given(@"I search the list of matches for ""([^""]*)""")]
        public async Task WhenISearchTheListOfMatchesFor(string name)
        {
            await employeesPage.fillSearchField(name);
            await employeesPage.clickSearchButton();
        }

        [Then(@"I should see the list of employees that matches for ""([^""]*)""")]
        public async Task ThenIShouldSeeTheListOfEmployeesThatMatchesFor(string name)
        {
            var expectedEmployees = PlaywrightHooks.Employees.FindAll(e => e.Name.StartsWith(name));
            await employeesPage.verifyEmployeeRowCount(expectedEmployees.Count);
            await employeesPage.verifyEmployeeList(expectedEmployees);
        }
    }
}
