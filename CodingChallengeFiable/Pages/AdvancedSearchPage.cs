using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable.Pages
{
	public class AdvancedSearchPage
	{
        public IWebDriver driver;
        public WebDriverWait wait;

        public AdvancedSearchPage(IWebDriver driver, WebDriverWait wait)
		{
			this.driver = driver;
			this.wait = wait;
		}
		//Search Criteria Fields
		IWebElement AdvancedSearchTextField => driver.FindElement(By.Id("SearchParameters_SearchText"));
		IWebElement AllNamesCheckbox => driver.FindElement(By.Id("SearchParameters_AllNames"));
		IWebElement EntityNameCheckbox => driver.FindElement(By.Id("SearchParameters_EntityName"));
		IWebElement BusinessNameCheckbox => driver.FindElement(By.Id("SearchParameters_BusinessName"));
		IWebElement TradingNameCheckbox => driver.FindElement(By.Id("SearchParameters_TradingName"));

		//Search Options Fields
		IWebElement AllSearchOption => driver.FindElement(By.Id("AllOptionsRadioButton"));
		IWebElement DeductibleSearchOption => driver.FindElement(By.Id("DgrOptionRadioButton"));
		IWebElement CharitySearchOption => driver.FindElement(By.Id("CharityOptionRadioButton"));

		//Location Fields
		IWebElement AllStateCheckbox => driver.FindElement(By.Id("SearchParameters_AllStates"));
        IWebElement ActCheckbox => driver.FindElement(By.Id("SearchParameters_ACT"));
        IWebElement NswCheckbox => driver.FindElement(By.Id("SearchParameters_NSW"));
        IWebElement NtCheckbox => driver.FindElement(By.Id("SearchParameters_NT"));
        IWebElement QldCheckbox => driver.FindElement(By.Id("SearchParameters_QLD"));
        IWebElement SaCheckbox => driver.FindElement(By.Id("SearchParameters_SA"));
        IWebElement TasCheckbox => driver.FindElement(By.Id("SearchParameters_TAS"));
        IWebElement VicCheckbox => driver.FindElement(By.Id("SearchParameters_VIC"));
        IWebElement WaCheckbox => driver.FindElement(By.Id("SearchParameters_WA"));
		IWebElement FilterByPostcodeOption => driver.FindElement(By.Id("PostcodeRadioButton"));
		IWebElement PostCodeTextField => driver.FindElement(By.Id("SearchParameters_Postcode"));

		//Search Button
		IWebElement SearchButton => driver.FindElement(By.XPath("//input[@name='SubmitButton']"));


		//Advanced Search Result
		IWebElement SearchResultTitle => driver.FindElement(By.XPath("//h1[contains(text(), 'Current details')]"));
		IWebElement CurrentDetailsTab => driver.FindElement(By.XPath("//a[contains(text(), 'Current details')]"));
		IWebElement HistoricalDetailsTab => driver.FindElement(By.XPath("//a[contains(text(), 'Historical details')]"));
		IWebElement AbnDetailsSection => driver.FindElement(By.XPath("//caption[contains(text(), 'ABN details')]"));
		IWebElement TradingNameSection => driver.FindElement(By.XPath("//caption[contains(text(), 'Trading')]"));
		IWebElement PdfIcon => driver.FindElement(By.XPath("//ul[@class='utilities']//li[@class='pdf']"));
        IWebElement PringIcon => driver.FindElement(By.XPath("//ul[@class='utilities']//li[@class='print']"));
        IWebElement EmailIcon => driver.FindElement(By.XPath("//ul[@class='utilities']//li[@class='email']"));
        IWebElement DeductibleGiftRecipientSection => driver.FindElement(By.XPath("//caption[contains(text(), 'Deductible gift recipient status ')]"));
		IWebElement HistoricalSearchResultTitle => driver.FindElement(By.XPath("//h1[contains(text(), 'Historical details for ABN ')]"));


		public (bool advancedSearchTextField, bool allNamesCheckbox, bool entityNameCheckbox, bool businessNameCheckbox, bool tradingNameCheckbox) SearchCriteriaIsDisplayed()
		{
			return (AdvancedSearchTextField.Displayed, AllNamesCheckbox.Displayed, EntityNameCheckbox.Displayed, BusinessNameCheckbox.Displayed, TradingNameCheckbox.Displayed);
		}

		public (bool allSearchOption, bool deductibleSearchOption, bool charitySearchOption) SearchOptionsIsDisplayed()
		{
			return (AllSearchOption.Displayed, DeductibleSearchOption.Displayed, CharitySearchOption.Displayed);
		}

		public (bool allStateCheckbox, bool actCheckbox, bool nswCheckbox, bool ntCheckbox, bool qldCheckbox, bool saCheckbox, bool tasCheckbox, bool vicCheckbox, bool waCheckbox) LocationStateIsDisplayed()
		{
			return (AllStateCheckbox.Displayed, ActCheckbox.Displayed, NswCheckbox.Displayed, NtCheckbox.Displayed, QldCheckbox.Displayed, SaCheckbox.Displayed, TasCheckbox.Displayed, VicCheckbox.Displayed, WaCheckbox.Displayed);
		}

		public (bool filterByPostCodeOption, bool postCodeTextField) LocationPostCodeIsDisplayed()
		{
			return (FilterByPostcodeOption.Displayed, PostCodeTextField.Displayed);
		}

		public bool SearchButtonIsDisplayed()
		{
			return SearchButton.Displayed;
		}

		public void UseAdvanceSearch(string abn)
		{
			AdvancedSearchTextField.EnterText(abn);
			SearchButton.ClickElement();
		}

		public bool AdvancedSearchResultTitleIsDisplayed()
		{
			return SearchResultTitle.Displayed;
		}

		public (bool currentDetailsTab, bool historicalDetailsTab, bool abnDetailsSection, bool tradingNameSection, bool deductibleGiftRecipientSection) ResultsTable()
		{
			return (CurrentDetailsTab.Displayed, HistoricalDetailsTab.Displayed, AbnDetailsSection.Displayed, TradingNameSection.Displayed, DeductibleGiftRecipientSection.Displayed);
		}

		public (bool pdfIcon, bool printIcon, bool emailIcon) SearchResultIcons()
		{
			return (PdfIcon.Displayed, PringIcon.Displayed, EmailIcon.Displayed);
		}

		public void HistoricalTabClick()
		{
			HistoricalDetailsTab.ClickElement();
		}

		public bool HistoricalSearchResultTitleIsDisplayed()
		{
			return HistoricalSearchResultTitle.Displayed;
		}
    }
}

