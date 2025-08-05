using System;
using CodingChallengeFiable.Pages;

namespace CodingChallengeFiable.Tests
{
	public class ToolsPageTests : BaseTest
	{
		[Test]
		public void ToolsAndResourcesPageCheck()
		{
			ToolsPage toolsPage = new ToolsPage(driver, this.wait);
			Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkClick();

			var toolsBanner = toolsPage.ToolsBannerIsDisplayed();

			Assert.IsTrue(toolsBanner);

		}

		[Test]
		public void WebServicesOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.WebServicesClick();

			var webServicesTitle = toolsPage.WebServicesTitleIsDisplayed();

			Assert.IsTrue(webServicesTitle);
        }

		[Test]
		public void AbnLookUpToolsOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.AbnLookupToolsClick();

			var abnLookupTitle = toolsPage.AbnLookupToolsTitleIsDisplayed();

			Assert.IsTrue(abnLookupTitle);
        }

		[Test]
		public void DeductibleGiftRecipientsOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.DeductibleGiftRecipientsClick();

			var deductibleGiftRecipientTitle = toolsPage.DeductibleGiftRecipientsTitleIsDisplayed();

			Assert.IsTrue(deductibleGiftRecipientTitle);
        }

		[Test]
		public void AtoAppOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.AtoAppClick();

			var atoAppTitle = toolsPage.AtoappTitleIsDisplayed();

			Assert.IsTrue(atoAppTitle);
        }

		[Test]
		public void QuickLinksOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.QuickLinksClick();

			var quickLinksTitle = toolsPage.QuickLinksTitleIsDisplayed();

			Assert.IsTrue(quickLinksTitle);
        }

		[Test]
		public void BulkExtractOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.BulkExtractClick();

			var bulkExtractTitle = toolsPage.BulkExtractTitleIsDisplayed();

			Assert.IsTrue(bulkExtractTitle);
        }

		[Test]
		public void AbnRefreshOption()
		{
            ToolsPage toolsPage = new ToolsPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

			homePage.ToolsLinkHover();
			homePage.AbnRefreshClick();

			var abnRefreshTitle = toolsPage.AbnRefreshTitleIsDisplayed();

			Assert.IsTrue(abnRefreshTitle);
        }
		
	}
}

