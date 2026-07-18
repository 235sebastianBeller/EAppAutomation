using System.Threading.Tasks;
using EaAppAutomationTesting.Hooks;
using EaAppAutomationTesting.Models;
using EaAppAutomationTesting.Pages;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace EaAppAutomationTesting.StepDefinitions
{
    [Binding]
    public class ManageEmployeesStepDefinitions
    {
        private readonly EmployeeListPage employeesPage;
        private Employee createdEmployee;

        public ManageEmployeesStepDefinitions()
        {
            this.employeesPage = new EmployeeListPage(PlaywrightHooks.Driver.Page);
        }

        [When(@"I create the following new employee")]
        public async Task WhenICreateTheFollowingNewEmployee(Table table)
        {
            createdEmployee = table.CreateInstance<Employee>();
            await employeesPage.createEmployee(createdEmployee);
        }

        [Then(@"the employee ""([^""]*)"" should appear in the employee list")]
        public async Task ThenTheEmployeeShouldAppearInTheEmployeeList(string name)
        {
            await employeesPage.verifyEmployeeInList(createdEmployee);
        }

        [Then(@"I delete the employee ""([^""]*)""")]
        public async Task ThenIDeleteTheEmployee(string name)
        {
            await employeesPage.deleteEmployee(name);
        }

        [Then(@"the employee ""([^""]*)"" should no longer appear in the employee list")]
        public async Task ThenTheEmployeeShouldNoLongerAppearInTheEmployeeList(string name)
        {
            await employeesPage.verifyEmployeeNotInList(name);
        }
    }
}
