using Lab_2.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using TechTalk.SpecFlow;


namespace Lab2.Steps
{
    [Binding]
    public class DepositSteps
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private CustomerPage customerPage;
        private DepositPage depositPage;
        private string initialBalance;

        [Given(@"I open the banking project site")]
        public void GivenIOpenTheBankingProjectSite()
        {
            driver = new ChromeDriver();
            loginPage = new LoginPage(driver);
            customerPage = new CustomerPage(driver);
            depositPage = new DepositPage(driver);

            loginPage.GoToSite("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        [When(@"I login as ""(.*)""")]
        public void WhenILoginAs(string customerName)
        {
            loginPage.LoginAs(customerName);
        }

        [When(@"I select account ""(.*)""")]
        public void WhenISelectAccount(string accountNumber)
        {
            customerPage.SelectAccount(accountNumber);
            customerPage.GoToDeposit();
            initialBalance = depositPage.GetBalance();
        }

        [When(@"I deposit ""(.*)""")]
        public void WhenIDeposit(string amount)
        {
            depositPage.MakeDeposit(amount);
        }


        [Then(@"My balance should be increased by ""(.*)""")]
        public void ThenMyBalanceShouldBeIncreasedBy(string amount)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

         
            var balanceElement = wait.Until(
                SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(
                    By.XPath("//div[@class='center']/strong[2]")
                )
            );

            string balanceText = balanceElement.Text.Trim();

            int actualBalance = int.Parse(balanceText);
            int expectedBalance = int.Parse(amount);

            Assert.AreEqual(expectedBalance, actualBalance, "Баланс не збігся");
        }

        [AfterScenario]
        public void CloseBrowser()
        {
            driver.Quit();
        }
        



    }
}
