using System;
using System.Text.Json;
using CodingChallengeFiable.Pages;

namespace CodingChallengeFiable.Tests
{
	public class AdvancedSearchTests : BaseTest
	{
		[Test]
		public void SearchCriteriaFieldsCheck()
		{
            Homepage homePage = new Homepage(driver, this.wait);
			AdvancedSearchPage advancedSearchPage = new AdvancedSearchPage(driver, this.wait);

            homePage.SearchLinkHover();
            homePage.AdvancedSearchClick();

			var searchCriteria = advancedSearchPage.SearchCriteriaIsDisplayed();
			var searchOption = advancedSearchPage.SearchOptionsIsDisplayed();
			var locationState = advancedSearchPage.LocationStateIsDisplayed();
			var locationPostCode = advancedSearchPage.LocationPostCodeIsDisplayed();

			Assert.IsTrue(searchCriteria.advancedSearchTextField && searchCriteria.allNamesCheckbox && searchCriteria.businessNameCheckbox && searchCriteria.entityNameCheckbox && searchCriteria.tradingNameCheckbox);

			Assert.IsTrue(searchOption.allSearchOption && searchOption.charitySearchOption && searchOption.deductibleSearchOption);

			Assert.IsTrue(locationState.allStateCheckbox && locationState.actCheckbox && locationState.nswCheckbox && locationState.ntCheckbox && locationState.qldCheckbox && locationState.saCheckbox && locationState.tasCheckbox && locationState.vicCheckbox && locationState.waCheckbox);

			Assert.IsTrue(locationPostCode.filterByPostCodeOption && locationPostCode.postCodeTextField);

        }

		[Test]
        [TestCaseSource(nameof(SearchJsonDataSearch))]
        public void SearchByAdvancedSearch(HomepageModel homepageModel)
		{
            Homepage homePage = new Homepage(driver, this.wait);
            AdvancedSearchPage advancedSearchPage = new AdvancedSearchPage(driver, this.wait);

			homePage.SearchLinkHover();
			homePage.AdvancedSearchClick();
			advancedSearchPage.UseAdvanceSearch(homepageModel.Abn);

            var advancedSearchResultTitle = advancedSearchPage.AdvancedSearchResultTitleIsDisplayed();
            var resultsTable = advancedSearchPage.ResultsTable();
            var searchResultIcons = advancedSearchPage.SearchResultIcons();

            Assert.IsTrue(advancedSearchResultTitle);
            Assert.IsTrue(searchResultIcons.pdfIcon && searchResultIcons.printIcon && searchResultIcons.emailIcon);
            Assert.IsTrue(resultsTable.currentDetailsTab && resultsTable.historicalDetailsTab && resultsTable.abnDetailsSection && resultsTable.tradingNameSection && resultsTable.deductibleGiftRecipientSection);

            advancedSearchPage.HistoricalTabClick();

            var historicalSearchResultTitle = advancedSearchPage.HistoricalSearchResultTitleIsDisplayed();

            Assert.IsTrue(historicalSearchResultTitle);
        }

        public static IEnumerable<HomepageModel> SearchJsonDataSearch()
        {
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData.json");
            var jsonString = File.ReadAllText(jsonFilePath);

            var homepageModel = JsonSerializer.Deserialize<List<HomepageModel>>(jsonString);

            foreach (var homepageData in homepageModel)
            {
                yield return homepageData;
            }

        }

        private void ReadJsonFile()
        {
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData.json");
            var jsonString = File.ReadAllText(jsonFilePath);

            var loginModel = JsonSerializer.Deserialize<HomepageModel>(jsonString);

            Console.WriteLine($"Abn: {loginModel.Abn}");
        }

    }
}

