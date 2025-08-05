using System;
using CodingChallengeFiable.Pages;

namespace CodingChallengeFiable.Tests
{
	public class StatisticalQueryTests : BaseTest
	{
		[Test]
		public void StatisticalQueryFieldCheck()
		{
            Homepage homePage = new Homepage(driver, this.wait);
			StatisticalQueryPage statisticalQueryPage = new StatisticalQueryPage(driver, this.wait);
            SearchPage searchPage = new SearchPage(driver, this.wait);

            homePage.SearchLinkHover();
            homePage.StatisticalQueryClick();

            var statisticalQueryTitle = searchPage.StatisticalQueryTitleIsDisplayed();
            var countOptionFields = statisticalQueryPage.CountOptionsIsDisplayed();
            var groupingByFields = statisticalQueryPage.GroupByOptions();
            var locationState = statisticalQueryPage.LocationStateIsDisplayed();
            var locationPostCode = statisticalQueryPage.LocationPostCodeIsDisplayed();

            Assert.IsTrue(statisticalQueryTitle);
            Assert.IsTrue(countOptionFields.activeAbnOption && countOptionFields.allAbnsOption && countOptionFields.countOptionsTitle && countOptionFields.newAbns && countOptionFields.registesredForGst && countOptionFields.yearSelection);
            Assert.IsTrue(groupingByFields.entityGroupOption && groupingByFields.entityTypeOption && groupingByFields.noGroupingOption);
            Assert.IsTrue(locationState.allStateCheckbox && locationState.actCheckbox && locationState.nswCheckbox && locationState.ntCheckbox && locationState.qldCheckbox && locationState.saCheckbox && locationState.tasCheckbox && locationState.vicCheckbox && locationState.waCheckbox);
            Assert.IsTrue(locationPostCode.filterByPostCodeOption && locationPostCode.postCodeTextField);
        }
	}
}

