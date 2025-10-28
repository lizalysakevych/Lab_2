using OpenQA.Selenium;

namespace Lab2.Pages
{
    public class CustomerPage
    {
        private readonly IWebDriver driver;

        public CustomerPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement AccountDropdown => driver.FindElement(By.Id("accountSelect"));
        private IWebElement DepositTab => driver.FindElement(By.XPath("//button[contains(text(),'Deposit')]"));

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
