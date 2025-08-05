using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable
{
	public class ToolsPage
	{
        public IWebDriver driver;
        public WebDriverWait wait;

        public ToolsPage(IWebDriver driver, WebDriverWait wait)
		{
			this.driver = driver;
			this.wait = wait;
		}

		IWebElement ToolsAndResourcesBanner => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Tools & resources')]"));

		IWebElement WebServicesTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Web services')]"));

        IWebElement AbnLookupToolsTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'ABN Lookup tools')]"));

        IWebElement DeductibleGiftRecipientsTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' Deductible gift recipients')]"));

        IWebElement AtoAppTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' ATO app')]"));

        IWebElement QuickLinksTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' Quick links')]"));

        IWebElement BulkExtractTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' Bulk extract')]"));

        IWebElement AbnRefreshTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' ABN refresh')]"));
			
        public bool ToolsBannerIsDisplayed()
		{
			return ToolsAndResourcesBanner.Displayed;
		}

		public bool WebServicesTitleIsDisplayed()
		{
			return WebServicesTitle.Displayed;
		}

		public bool AbnLookupToolsTitleIsDisplayed()
		{
			return AbnLookupToolsTitle.Displayed;
		}

		public bool DeductibleGiftRecipientsTitleIsDisplayed()
		{
			return DeductibleGiftRecipientsTitle.Displayed;
		}

		public bool AtoappTitleIsDisplayed()
		{
			return AtoAppTitle.Displayed;
		}

		public bool QuickLinksTitleIsDisplayed()
		{
			return QuickLinksTitle.Displayed;
		}

		public bool BulkExtractTitleIsDisplayed()
		{
			return BulkExtractTitle.Displayed;
		}

		public bool AbnRefreshTitleIsDisplayed()
		{
			return AbnRefreshTitle.Displayed;
		}
	}
}

