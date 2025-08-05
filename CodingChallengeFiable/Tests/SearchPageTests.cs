using System;
using CodingChallengeFiable.Pages;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable.Tests
{
	public class SearchPageTests : BaseTest
	{

		[Test]
		public void SearchPageCheck()
		{
			SearchPage searchPage = new SearchPage(driver, this.wait);
			Homepage homepage = new Homepage(driver, this.wait);

			//WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

			homepage.SearchLinkClick();
			//searchPage.WaitToLoad();

			var searchBanner = searchPage.SearchTitleIsDisplayed();
			
			Assert.IsTrue(searchBanner);
			
		}

		[Test]
		public void AdvancedSearchOption()
		{
			SearchPage searchPage = new SearchPage(driver, this.wait);
			Homepage homepage = new Homepage(driver, this.wait);

			homepage.SearchLinkHover();
			homepage.AdvancedSearchClick();

			var advancedSearchBanner = searchPage.AdvancedSearchTitleIsDisplayed();

			Assert.IsTrue(advancedSearchBanner);

			

		}

		[Test]
		public void StatisticalQueryOption()
		{
            SearchPage searchPage = new SearchPage(driver, this.wait);
            Homepage homepage = new Homepage(driver, this.wait);

            homepage.SearchLinkHover();
            homepage.StatisticalQueryClick();

            var statisticalQueryBanner = searchPage.StatisticalQueryTitleIsDisplayed();

            Assert.IsTrue(statisticalQueryBanner);
        }
	}
}

