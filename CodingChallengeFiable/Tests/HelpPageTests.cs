using System;
using CodingChallengeFiable.Pages;

namespace CodingChallengeFiable.Tests
{
	public class HelpPageTests : BaseTest
	{
        [Test]
        public void HelpPageCheck()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkClick();

            var helpBanner = helpPage.HelpBannerIsDisplayed();

            Assert.IsTrue(helpBanner);

        }

        [Test]
        public void UpdateAbnOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.UpdateAbnDetailsClick();

            var updateAbnTitle = helpPage.UpdateAbnTitleIsDisplayed();

            Assert.IsTrue(updateAbnTitle);
        }

        [Test]
        public void FaqsOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.FaqsClick();

            var faqsTitle = helpPage.FaqsTitleIsDisplayed();

            Assert.IsTrue(faqsTitle);
        }

        [Test]
        public void GlossaryOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.GlossaryClick();

            var glossaryTitle = helpPage.GlossaryTitleIsDisplayed();

            Assert.IsTrue(glossaryTitle);
        }

        [Test]
        public void DeductibleGiftRecipientsHelpOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.DeductibleGiftRecipientsHelpClick();

            var deductibleGiftRecipientHelpTitle = helpPage.DeductibleGiftRecipientsHelpTitleIsDisplayed();

            Assert.IsTrue(deductibleGiftRecipientHelpTitle);
        }

        [Test]
        public void CharitableTaxConcessionsOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.CharitableTaxConcessionsClick();

            var charitableTaxConcessionsTitle = helpPage.CharitableTaxConcessionsTitleIsDisplayed();

            Assert.IsTrue(charitableTaxConcessionsTitle);
        }

        [Test]
        public void SearchTipsOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.SearchTipsClick();

            var searchTipsTitle = helpPage.SearchTipsTitleIsDisplayed();

            Assert.IsTrue(searchTipsTitle);
        }

        [Test]
        public void EntityTypesOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.EntityTypesClick();

            var entityTypesTitle = helpPage.EntityTypesTitleIsDisplayed();

            Assert.IsTrue(entityTypesTitle);
        }

        [Test]
        public void GovernmentAgenciesOption()
        {
            HelpPage helpPage = new HelpPage(driver, this.wait);
            Homepage homePage = new Homepage(driver, this.wait);

            homePage.HelpLinkHover();
            homePage.GovernmentAgenciesClick();

            var governmentAgenciesTitle = helpPage.GovenmentAgenciesTitleIsDisplayed();

            Assert.IsTrue(governmentAgenciesTitle);
        }

    }
}

