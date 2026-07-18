using System;
using System.Collections.Generic;
using System.Linq;
using EaAppAutomationTesting.Hooks;
using EaAppAutomationTesting.Pages;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace EaAppAutomationTesting.StepDefinitions
{
    [Binding]
    public class DisplayHomePageInfoStepDefinitions
    {
        private readonly HomePage homePage;
        private readonly AboutPage aboutPage;
        private readonly DashboardPage dashboardPage;
        private readonly EmployeeListPage employeeListPage;

        public DisplayHomePageInfoStepDefinitions()
        {
            this.homePage = new HomePage(PlaywrightHooks.Driver.Page);
            this.aboutPage = new AboutPage(PlaywrightHooks.Driver.Page);
            this.dashboardPage = new DashboardPage(PlaywrightHooks.Driver.Page);
            this.employeeListPage = new EmployeeListPage(PlaywrightHooks.Driver.Page);
        }

        [When(@"I click on the ""About"" navigation link")]
        public async Task WhenIClickOnTheAboutNavigationLink()
        {
            await homePage.clickAboutNavLink();
        }

        [When(@"I click on the ""Dashboard"" navigation link")]
        public async Task WhenIClickOnTheDashboardNavigationLink()
        {
            await homePage.clickDashboardNavLink();
        }

        [Then(@"I should see the About page hero title")]
        public async Task ThenIShouldSeeTheAboutPageHeroTitle()
        {
            await aboutPage.verifyHeroTitleIsVisible();
        }

        [Then(@"I should see the ""([^""]*)"" section")]
        public async Task ThenIShouldSeeTheSection(string sectionTitle)
        {
            await aboutPage.verifySectionTitleIsVisible(sectionTitle);
        }

        [Then(@"I should see the following value card titles")]
        public async Task ThenIShouldSeeTheFollowingValueCardTitles(Table table)
        {
            List<string> expectedTitles = table.Rows.Select(row => row["ValueTitle"]).ToList();
            await aboutPage.verifyValueCardTitles(expectedTitles);
        }

        [Then(@"I should see the ""([^""]*)"" heading")]
        public async Task ThenIShouldSeeTheHeading(string headingText)
        {
            await dashboardPage.verifyHeadingContains(headingText);
        }

        [Then(@"the dashboard total employees count should match the employee list")]
        public async Task ThenTheDashboardTotalEmployeesCountShouldMatchTheEmployeeList()
        {
            int dashboardCount = await dashboardPage.getTotalEmployeesCount();
            await homePage.clickEmployeesNavLink();
            int listCount = await employeeListPage.getEmployeeRowCount();
            Assert.AreEqual(listCount, dashboardCount);
        }
    }
}
