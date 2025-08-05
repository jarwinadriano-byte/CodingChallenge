using System;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace CodingChallengeFiable
{
	public class BaseTest
	{
        public IWebDriver driver;
        public WebDriverWait wait;
        private ExtentHtmlReporter _extent;
        private ExtentTest _test;

        [SetUp]
        public void Setup()
        {

            //var htmlReporter = new ExtentHtmlReporter("C:\\TestResults\\MyReport.html");
            //_extent = new ExtentHtmlReporter();
            //_extent.(htmlReporter);

            driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://abr.business.gov.au/");

            driver.Manage().Window.Maximize();

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

        }   

        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}

