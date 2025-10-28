using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
namespace Lab_2.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10)); 
        }




        private IWebElement CustomerLoginButton => wait.Until(
     ExpectedConditions.ElementToBeClickable(
         By.XPath("//button[normalize-space(text())='Customer Login']"))
 );

        private IWebElement UserDropdown => wait.Until(ExpectedConditions.ElementIsVisible(By.Id("userSelect")));

        private IWebElement LoginButton => wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[normalize-space(text())='Login']")));


        public void GoToSite(string url) => driver.Navigate().GoToUrl(url);

        public void LoginAs(string customerName)
        {
            CustomerLoginButton.Click();
            var selectElement = new OpenQA.Selenium.Support.UI.SelectElement(UserDropdown);
            selectElement.SelectByText(customerName);
            LoginButton.Click();
        }
    }
}
