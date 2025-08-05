using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable.Pages
{
	public class Homepage : BaseTest
	{
        public IWebDriver driver;
        public WebDriverWait wait;

        public Homepage(IWebDriver driver, WebDriverWait wait)
		{
            this.driver = driver;
            this.wait = wait;
        }
        
        IWebElement SearchAbnField => driver.FindElement(By.Id("SearchText"));

        IWebElement SearchAbnIcon => driver.FindElement(By.Id("MainSearchButton"));

        //Banner Links

        IWebElement HomeIconLink => driver.FindElement(By.Id("HyperlinkHomeTop"));

        IWebElement SearchDropdownLink => driver.FindElement(By.XPath("//a[@href='/Search/Index']"));

        IWebElement ToolsAndResourcesDropdownLink => driver.FindElement(By.XPath("//a[@href='/Tools']"));

        IWebElement HelpDropdownLink => driver.FindElement(By.XPath("//div[@class='nav main-navigation']//a[@href='/Help']"));

        //Under Search dropdown

        IWebElement AdvancedSearchLink => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Advanced')]"));

        IWebElement StatisticalQuery => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Statistical query')]"));

        //Under Tools and Resources dropdown

        IWebElement WebServices => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Web services')]"));

        IWebElement AbnLookupTools => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'ABN Lookup tools')]"));

        IWebElement DeductibleGiftRecipients => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Deductible') and @href='/Tools/DgrListing']"));

        IWebElement AtoApp => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'ATO app')]"));

        IWebElement QuickLinks => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Quick links')]"));

        IWebElement BulkExtract => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Bulk extract')]"));

        IWebElement AbnRefresh => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'ABN refresh')]"));

        //Under Help dropdown

        IWebElement UpdateAbnDetails => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Update your ABN details')]"));

        IWebElement Faqs => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Frequently asked questions')]"));

        IWebElement Glossary => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Glossary')]"));

        IWebElement DeductibleGiftRecipientsHelp => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Deductible') and @href='/Help/DGR']"));

        IWebElement CharitableTaxConcessions => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Charitable tax concessions')]"));

        IWebElement SearchTips => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Search tips')]"));

        IWebElement EntityTypes => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Entity types')]"));

        IWebElement GovernmentAgencies => driver.FindElement(By.XPath("//ul[@class='sub-menu']//a[contains(text(), 'Government agencies')]"));

        //Click Search Link
        public void SearchLinkClick()
        {
            SearchDropdownLink.ClickElement();
            
        }

        //Hover on Search Link
        public void SearchLinkHover()
        {
            Actions action = new Actions(driver);
            action.MoveToElement(SearchDropdownLink).Perform();
            //SearchDropdownLink.HoverElement(driver);

        }

        //Search Options
        public void AdvancedSearchClick()
        {
            AdvancedSearchLink.ClickElement();
        }

        public void StatisticalQueryClick()
        {
            StatisticalQuery.ClickElement();
        }

        //Click Tools Link
        public void ToolsLinkClick()
        {
            ToolsAndResourcesDropdownLink.ClickElement();
        }

        //Hover on Tools Link
        public void ToolsLinkHover()
        {
            Actions action = new Actions(driver);
            action.MoveToElement(ToolsAndResourcesDropdownLink).Perform();
        }

        //Tool and Resources Options
        public void WebServicesClick()
        {
            WebServices.ClickElement();
        }

        public void AbnLookupToolsClick()
        {
            AbnLookupTools.ClickElement();
        }

        public void DeductibleGiftRecipientsClick()
        {
            DeductibleGiftRecipients.ClickElement();
        }

        public void AtoAppClick()
        {
            AtoApp.ClickElement();
        }

        public void QuickLinksClick()
        {
            QuickLinks.ClickElement();
        }

        public void BulkExtractClick()
        {
            BulkExtract.ClickElement();
        }

        public void AbnRefreshClick()
        {
            AbnRefresh.ClickElement();
        }

        //Click Tools Link
        public void HelpLinkClick()
        {
            HelpDropdownLink.ClickElement();
        }

        //Hover on Tools Link
        public void HelpLinkHover()
        {
            Actions action = new Actions(driver);
            action.MoveToElement(HelpDropdownLink).Perform();
        }

        //Help Options

        public void UpdateAbnDetailsClick()
        {
            UpdateAbnDetails.ClickElement();
        }

        public void FaqsClick()
        {
            Faqs.ClickElement();
        }

        public void GlossaryClick()
        {
            Glossary.ClickElement();
        }

        public void DeductibleGiftRecipientsHelpClick()
        {
            DeductibleGiftRecipientsHelp.ClickElement();
        }

        public void CharitableTaxConcessionsClick()
        {
            CharitableTaxConcessions.ClickElement();
        }

        public void SearchTipsClick()
        {
            SearchTips.ClickElement();
        }

        public void EntityTypesClick()
        {
            EntityTypes.ClickElement();
        }

        public void GovernmentAgenciesClick()
        {
            GovernmentAgencies.ClickElement();
        }

        public void SearchForAbn(string abn)
        {
            SearchAbnField.EnterText(abn);
            SearchAbnIcon.ClickElement();

        }


        public (bool homeIconLink, bool toolsLink, bool helpLink, bool searchLink) IsDisplayed()
        {
            return (HomeIconLink.Displayed, ToolsAndResourcesDropdownLink.Displayed, HelpDropdownLink.Displayed, SearchDropdownLink.Displayed);
        }

    }
}

