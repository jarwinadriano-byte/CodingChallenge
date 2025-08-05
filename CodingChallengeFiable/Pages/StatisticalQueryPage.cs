using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable.Pages
{
	public class StatisticalQueryPage
	{
        public IWebDriver driver;
        public WebDriverWait wait;

        public StatisticalQueryPage(IWebDriver driver, WebDriverWait wait)
		{
			this.driver = driver;
			this.wait = wait;
		}
		//Count Options
        IWebElement StatisticalQueryTitle => driver.FindElement(By.XPath("//div[@class='content-main']//h1[contains(text(), 'Statistical query')]"));
		IWebElement CountOptionsTitle => driver.FindElement(By.XPath("//legend[contains(text(), 'Count options')]"));
		IWebElement AllAbnsOption => driver.FindElement(By.Id("AllAbns"));
		IWebElement ActiveAbnsOption => driver.FindElement(By.Id("ActiveAbns"));
		IWebElement NewAbns => driver.FindElement(By.Id("NewAbns"));
		IWebElement YearSelection => driver.FindElement(By.Id("Year"));
		IWebElement RegisteredForGst => driver.FindElement(By.Id("RegisteredForGst"));
		//Group By Options
		IWebElement NoGroupingOption => driver.FindElement(By.Id("NoGrouping"));
		IWebElement EntityGroupOption => driver.FindElement(By.Id("ParentEntityType"));
		IWebElement EntityTypeOption => driver.FindElement(By.Id("EntityType"));
        //Location Fields
        IWebElement LocationTitle => driver.FindElement(By.XPath("//legend[contains(text(), 'Location')]"));
        IWebElement AllStateCheckbox => driver.FindElement(By.Id("AllStates"));
        IWebElement ActCheckbox => driver.FindElement(By.Id("ACT"));
        IWebElement NswCheckbox => driver.FindElement(By.Id("NSW"));
        IWebElement NtCheckbox => driver.FindElement(By.Id("NT"));
        IWebElement QldCheckbox => driver.FindElement(By.Id("QLD"));
        IWebElement SaCheckbox => driver.FindElement(By.Id("SA"));
        IWebElement TasCheckbox => driver.FindElement(By.Id("TAS"));
        IWebElement VicCheckbox => driver.FindElement(By.Id("VIC"));
        IWebElement WaCheckbox => driver.FindElement(By.Id("WA"));
        IWebElement FilterByPostcodeOption => driver.FindElement(By.Id("PostcodeRadioButton"));
        IWebElement PostCodeTextField => driver.FindElement(By.Id("Postcode"));

        //Search Button
        IWebElement SearchButton => driver.FindElement(By.XPath("//input[@name='SubmitButton']"));


        public (bool countOptionsTitle, bool allAbnsOption, bool activeAbnOption, bool newAbns, bool yearSelection, bool registesredForGst) CountOptionsIsDisplayed()
        {
            return (CountOptionsTitle.Displayed, AllAbnsOption.Displayed, ActiveAbnsOption.Displayed, NewAbns.Displayed, YearSelection.Displayed, RegisteredForGst.Displayed);
        }

        public (bool noGroupingOption, bool entityGroupOption, bool entityTypeOption) GroupByOptions()
        {
            return (NoGroupingOption.Displayed, EntityGroupOption.Displayed, EntityTypeOption.Displayed);
        }

        public (bool allStateCheckbox, bool actCheckbox, bool nswCheckbox, bool ntCheckbox, bool qldCheckbox, bool saCheckbox, bool tasCheckbox, bool vicCheckbox, bool waCheckbox) LocationStateIsDisplayed()
        {
            return (AllStateCheckbox.Displayed, ActCheckbox.Displayed, NswCheckbox.Displayed, NtCheckbox.Displayed, QldCheckbox.Displayed, SaCheckbox.Displayed, TasCheckbox.Displayed, VicCheckbox.Displayed, WaCheckbox.Displayed);
        }

        public (bool filterByPostCodeOption, bool postCodeTextField) LocationPostCodeIsDisplayed()
        {
            return (FilterByPostcodeOption.Displayed, PostCodeTextField.Displayed);
        } 
    }
}

