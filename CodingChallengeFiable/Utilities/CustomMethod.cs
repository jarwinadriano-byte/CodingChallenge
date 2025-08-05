using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;


namespace CodingChallengeFiable
{
    public static class CustomMethod
	{
		public static void ClickElement(this IWebElement locator)
		{
			locator.Click();
		}

		public static void SubmitElement(this IWebElement locator)
		{
			locator.Submit();
		}

		//public static void HoverElement(this IWebElement locator, IWebDriver driver)
		//{
		//	Actions action = new Actions(driver);
		//	locator.HoverElement(driver);
		//}

		public static void EnterText(this IWebElement locator, string text)
		{
			locator.SendKeys(text);
		}

		public static void SelectDropDownByText(this IWebElement locator, string text)
		{
			SelectElement selectElement = new SelectElement(locator);
			selectElement.SelectByText(text);
		}

		public static void SelectDropdownByValue(this IWebElement locator, string text)
		{
			SelectElement selectElement = new SelectElement(locator);
			selectElement.SelectByValue(text);
		}

		public static void MultiSelectElements(this IWebElement locator, string[] values)
		{
			SelectElement multiSelect = new SelectElement(locator);

			foreach(var value in values)
			{
				multiSelect.SelectByValue(value);
			}
		}

		public static List<string> GetAllSelectedLists(this IWebElement locator)
		{
			List<string> options = new List<string>();
			SelectElement multiSelect = new SelectElement(locator);

			IList<IWebElement> selectedOption = multiSelect.AllSelectedOptions;

			foreach (IWebElement option in selectedOption)
			{
				options.Add(option.Text);
			}

			return options;
		}

	}
}

