using System;
using System.Text.Json;
using CodingChallengeFiable.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CodingChallengeFiable.Tests
{
    public class HomepageTests : BaseTest
    {


        [Test]
        public void HomepageBannerLinksCheck()
        {
            Homepage homepage = new Homepage(driver, wait);

            var homeBanner = homepage.IsDisplayed();

            Assert.IsTrue(homeBanner.homeIconLink && homeBanner.toolsLink && homeBanner.helpLink && homeBanner.searchLink);
        }

        [Test]
        [TestCaseSource(nameof(SearchJsonDataSearch))]

        public void SearchAbn(HomepageModel homepageModel)
        {


            Homepage homepage = new Homepage(driver, wait);



            homepage.SearchForAbn(homepageModel.Abn);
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


