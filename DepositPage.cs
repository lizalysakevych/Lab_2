using OpenQA.Selenium;

namespace Lab2.Pages
{
    public class DepositPage
    {
        private readonly IWebDriver driver;

        public DepositPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement AmountInput => driver.FindElement(By.XPath("//input[@ng-model='amount']"));
        private IWebElement DepositButton => driver.FindElement(By.XPath("//button[@type='submit']"));
        private IWebElement BalanceLabel => driver.FindElement(By.XPath("//strong[@ng-bind='amount']"));

        public void MakeDeposit(string amount)
        {
            AmountInput.Clear();
            AmountInput.SendKeys(amount);
            DepositButton.Click();
        }

        public string GetBalance()
        {
            return BalanceLabel.Text;
        }
    }
}
