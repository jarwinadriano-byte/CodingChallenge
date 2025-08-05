using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace CodingChallengeFiable.Pages
{
	public class SearchPage : BaseTest
	{
		public IWebDriver driver;
		public WebDriverWait wait;

		public SearchPage(IWebDriver driver, WebDriverWait wait)
		{
			this.driver = driver;
			this.wait = wait;
		}

		IWebElement SearchTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Search')]"));

		IWebElement AdvancedSearchTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Advanced search')]"));

		IWebElement StatisticalQueryTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Statistical query')]"));


		public bool SearchTitleIsDisplayed()
		{
			return SearchTitle.Displayed;
		}

		public bool AdvancedSearchTitleIsDisplayed()
		{
			return AdvancedSearchTitle.Displayed;
		}

		public bool StatisticalQueryTitleIsDisplayed()
		{
			return StatisticalQueryTitle.Displayed;
		}

		public void WaitToLoad()
		{
			wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#content-main")));
		}

		
	}
}

