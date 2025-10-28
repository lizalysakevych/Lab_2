using Lab2.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;
using NUnit.Framework;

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
            int expected = int.Parse(initialBalance) + int.Parse(amount);
            int actual = int.Parse(depositPage.GetBalance());

            Assert.AreEqual(expected, actual, "Баланс після депозиту не збігається!");
            driver.Quit();
        }
    }
}
