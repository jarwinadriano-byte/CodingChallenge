using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable.Pages
{
	public class HelpPage
	{
        public IWebDriver driver;
        public WebDriverWait wait;

        public HelpPage(IWebDriver driver, WebDriverWait wait)
		{
			this.driver = driver;
			this.wait = wait;
		}

        IWebElement HelpBanner => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Help')]"));

        IWebElement UpdateAbnTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Update your ABN details')]"));

        IWebElement FaqsTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Frequently Asked Questions (FAQs)')]"));

        IWebElement GlossaryTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Glossary')]"));

        IWebElement DeductibleGiftRecipientsHelpTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' Deductible gift recipients')]"));

        IWebElement CharitableTaxConcessionsTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Charitable tax concessions')]"));

        IWebElement SearchTipsTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Search tips')]"));

        IWebElement EntityTypesTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), ' Entity types')]"));

        IWebElement GovenmentAgenciesTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Government agencies')]"));

        public bool HelpBannerIsDisplayed()
        {
            return HelpBanner.Displayed;
        }

        public bool UpdateAbnTitleIsDisplayed()
        {
            return UpdateAbnTitle.Displayed;
        }

        public bool FaqsTitleIsDisplayed()
        {
            return FaqsTitle.Displayed;
        }

        public bool GlossaryTitleIsDisplayed()
        {
            return GlossaryTitle.Displayed;
        }

        public bool DeductibleGiftRecipientsHelpTitleIsDisplayed()
        {
            return DeductibleGiftRecipientsHelpTitle.Displayed;
        }

        public bool CharitableTaxConcessionsTitleIsDisplayed()
        {
            return CharitableTaxConcessionsTitle.Displayed;
        }

        public bool SearchTipsTitleIsDisplayed()
        {
            return SearchTipsTitle.Displayed;
        }

        public bool EntityTypesTitleIsDisplayed()
        {
            return EntityTypesTitle.Displayed;
        }

        public bool GovenmentAgenciesTitleIsDisplayed()
        {
            return GovenmentAgenciesTitle.Displayed;
        }
    }
}

