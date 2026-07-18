using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using EaAppAutomationTesting.Models;
using Microsoft.Playwright;
using NUnit.Framework;

namespace EaAppAutomationTesting.Pages
{
    public class EmployeeListPage
    {
        private IPage page;

        private static readonly Dictionary<int, string> GradeLabels = new Dictionary<int, string>
        {
            { 1, "Junior" },
            { 2, "Middle" },
            { 3, "Senior" },
            { 4, "C-Level" }
        };

        private ILocator employeesTable => page.Locator("table");
        private ILocator employeeRows => employeesTable.Locator("tbody tr");
        private ILocator searchField => page.Locator("input[name=searchTerm]");
        private ILocator emailSearchField => page.Locator("input[name=emailTerm]");
        private ILocator gradeFilterSelect => page.Locator("select[name=gradeFilter]");
        private ILocator searchButton => page.Locator("button.btn-search");
        private ILocator createEmployeeLink => page.Locator("a.btn-create");
        private ILocator employeeCountBadge => page.Locator(".stat-badge");

        private ILocator nameInputCreate => page.Locator("#Name");
        private ILocator ageInputCreate => page.Locator("#Age");
        private ILocator salaryInputCreate => page.Locator("#Salary");
        private ILocator durationInputCreate => page.Locator("#DurationWorked");
        private ILocator gradeSelectCreate => page.Locator("#Grade");
        private ILocator emailInputCreate => page.Locator("#Email");
        private ILocator createSubmitButton => page.Locator("button.btn-submit");

        private ILocator deleteConfirmButton => page.Locator("button.btn-danger");

        private static int ParseCurrency(string text)
            => (int)decimal.Parse(text.Replace("$", "").Replace(",", "").Trim(), CultureInfo.InvariantCulture);

        private static int ParseLeadingNumber(string text)
            => int.Parse(new string(text.TakeWhile(c => char.IsDigit(c)).ToArray()), CultureInfo.InvariantCulture);

        private ILocator RowByName(string name)
            => employeesTable.Locator($"tbody tr:has(.emp-name:text-is('{name}'))");

        public async Task clickOnEmployeeListLink()
        {
            await page.Locator(".ea-navbar a[href='/Employee']").ClickAsync();
        }

        public async Task<int> getEmployeeRowCount()
            => await employeeRows.CountAsync();

        public async Task<int> getEmployeeCountFromBadge()
        {
            string text = await employeeCountBadge.InnerTextAsync();
            var digits = new string(text.SkipWhile(c => !char.IsDigit(c)).TakeWhile(char.IsDigit).ToArray());
            return int.Parse(digits, CultureInfo.InvariantCulture);
        }

        public async Task<List<string>> getVisibleEmployeeNames()
        {
            var names = await page.Locator(".emp-name").AllInnerTextsAsync();
            return names.ToList();
        }

        public async Task verifyEmployeeInList(Employee expectedEmployee)
        {
            ILocator row = RowByName(expectedEmployee.Name);
            Assert.AreEqual(1, await row.CountAsync(), $"Expected exactly one row for employee '{expectedEmployee.Name}'");

            string salaryText = await row.Locator(".salary-cell").InnerTextAsync();
            Assert.AreEqual(expectedEmployee.Salary, ParseCurrency(salaryText));

            string durationText = await row.Locator(".duration-cell").InnerTextAsync();
            Assert.AreEqual(expectedEmployee.DurationWorked, ParseLeadingNumber(durationText));

            string gradeText = await row.Locator(".grade-badge").InnerTextAsync();
            Assert.AreEqual(GradeLabels[expectedEmployee.Grade], gradeText.Trim());

            string emailText = await row.Locator(".emp-email").InnerTextAsync();
            Assert.AreEqual(expectedEmployee.Email, emailText.Trim());
        }

        public async Task verifyEmployeeList(List<Employee> employees)
        {
            foreach (var employee in employees)
            {
                await verifyEmployeeInList(employee);
            }
        }

        public async Task verifyEmployeeRowCount(int expectedCount)
        {
            Assert.AreEqual(expectedCount, await getEmployeeRowCount());
        }

        public async Task verifyEmployeeNotInList(string name)
        {
            Assert.AreEqual(0, await RowByName(name).CountAsync());
        }

        public async Task verifyAllVisibleNamesContain(string term)
        {
            var names = await getVisibleEmployeeNames();
            foreach (var name in names)
            {
                StringAssert.Contains(term.ToLowerInvariant(), name.ToLowerInvariant());
            }
        }

        public async Task fillSearchField(string name)
        {
            await searchField.FillAsync(name);
        }

        public async Task fillEmailSearchField(string email)
        {
            await emailSearchField.FillAsync(email);
        }

        public async Task selectGradeFilter(string gradeValue)
        {
            await gradeFilterSelect.SelectOptionAsync(gradeValue);
        }

        public async Task clickSearchButton()
        {
            await searchButton.ClickAsync();
        }

        public async Task clickCreateEmployeeLink()
        {
            await createEmployeeLink.ClickAsync();
        }

        public async Task fillCreateEmployeeForm(Employee employee)
        {
            await nameInputCreate.FillAsync(employee.Name);
            await ageInputCreate.FillAsync(employee.Age.ToString(CultureInfo.InvariantCulture));
            await salaryInputCreate.FillAsync(employee.Salary.ToString(CultureInfo.InvariantCulture));
            await durationInputCreate.FillAsync(employee.DurationWorked.ToString(CultureInfo.InvariantCulture));
            await gradeSelectCreate.SelectOptionAsync(employee.Grade.ToString(CultureInfo.InvariantCulture));
            await emailInputCreate.FillAsync(employee.Email);
        }

        public async Task submitCreateEmployeeForm()
        {
            await createSubmitButton.ClickAsync();
        }

        public async Task createEmployee(Employee employee)
        {
            await clickCreateEmployeeLink();
            await fillCreateEmployeeForm(employee);
            await submitCreateEmployeeForm();
        }

        public async Task deleteEmployee(string name)
        {
            ILocator row = RowByName(name);
            await row.Locator("a.btn-del").ClickAsync();
            await deleteConfirmButton.ClickAsync();
        }

        public EmployeeListPage(IPage page)
        {
            this.page = page;
        }
    }
}
