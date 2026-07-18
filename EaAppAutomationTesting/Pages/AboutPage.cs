using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace EaAppAutomationTesting.Pages
{
    public class AboutPage
    {
        private IPage page;

        public AboutPage(IPage page)
        {
            this.page = page;
        }

        private ILocator heroTitle() => page.Locator(".about-hero h1");
        private ILocator sectionTitles() => page.Locator(".section-title span");
        private ILocator valueCardTitles() => page.Locator(".value-card h4");
        private ILocator statCards() => page.Locator(".stat-card");

        public async Task verifyHeroTitleIsVisible()
            => await Assertions.Expect(this.heroTitle()).ToBeVisibleAsync();

        public async Task verifySectionTitleIsVisible(string text)
        {
            var section = sectionTitles().Filter(new LocatorFilterOptions { HasTextString = text });
            await Assertions.Expect(section).ToBeVisibleAsync();
        }

        public async Task verifyValueCardTitles(List<string> expectedTitles)
        {
            var actualTitles = (await valueCardTitles().AllInnerTextsAsync()).ToList();
            foreach (var expectedTitle in expectedTitles)
            {
                Assert.Contains(expectedTitle, actualTitles);
            }
        }

        public async Task verifyStatCardsArePresent()
        {
            int count = await statCards().CountAsync();
            Assert.Greater(count, 0);
        }
    }
}
