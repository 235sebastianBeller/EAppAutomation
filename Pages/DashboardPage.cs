using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace EaAppAutomationTesting.Pages
{
    public class DashboardPage
    {
        private IPage page;

        public DashboardPage(IPage page)
        {
            this.page = page;
        }

        private ILocator heading() => page.Locator("h1");
        private ILocator totalEmployeesValue() => page.Locator(".stat-cards .sc-blue .sc-value");

        public async Task verifyHeadingContains(string text)
            => await Assertions.Expect(this.heading()).ToContainTextAsync(text);

        public async Task<int> getTotalEmployeesCount()
        {
            string text = await totalEmployeesValue().InnerTextAsync();
            return int.Parse(text.Trim(), CultureInfo.InvariantCulture);
        }
    }
}
