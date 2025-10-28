using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Lab2.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement CustomerLoginButton => driver.FindElement(By.XPath("//button[contains(text(),'Customer Login')]"));
        private IWebElement UserDropdown => driver.FindElement(By.Id("userSelect"));
        private IWebElement LoginButton => driver.FindElement(By.XPath("//button[text()='Login']"));

        public void GoToSite(string url) => driver.Navigate().GoToUrl(url);

        public void LoginAs(string customerName)
        {
            CustomerLoginButton.Click();
            var selectElement = new SelectElement(UserDropdown);
            selectElement.SelectByText(customerName);
            LoginButton.Click();
        }
    }
}
