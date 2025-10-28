using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Lab_2.Pages
{
    public class CustomerPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public CustomerPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }


        private IWebElement AccountDropdown => wait.Until(
    ExpectedConditions.ElementIsVisible(By.Id("accountSelect"))
);

        private IWebElement DepositTab => wait.Until(
            ExpectedConditions.ElementToBeClickable(By.XPath("//button[normalize-space(text())='Deposit']"))
        );


        public void SelectAccount(string accountNumber)
        {
            var select = new OpenQA.Selenium.Support.UI.SelectElement(AccountDropdown);
            select.SelectByText(accountNumber);
        }

        public void GoToDeposit()
        {
            DepositTab.Click();
        }
    }
}
