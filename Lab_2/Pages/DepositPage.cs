using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Globalization;
using System.Linq;

namespace Lab_2.Pages
{
    public class DepositPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public DepositPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Вкладка Deposit
        private IWebElement DepositTab => wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath("//button[contains(text(),'Deposit')]")
        ));

        // Поле для введення суми
        private IWebElement AmountInput => wait.Until(driver =>
        {
            var elem = driver.FindElement(By.XPath("//input[@ng-model='amount']"));
            return (elem.Displayed && elem.Enabled) ? elem : null;
        });

        // Кнопка Deposit
        private IWebElement DepositButton => wait.Until(ExpectedConditions.ElementToBeClickable(
            By.XPath("//button[@type='submit']")
        ));

        // Баланс
        private IWebElement BalanceLabel => wait.Until(driver =>
        {
            var elem = driver.FindElement(By.CssSelector("strong.ng-binding, span.ng-binding"));
            return !string.IsNullOrEmpty(elem.Text) ? elem : null;
        });

        /// <summary>
        /// Робимо депозит. Використовуємо JS для введення значення та тригеримо події Angular.
        /// </summary>
        //   public void MakeDeposit(string amount)
        //    {
        //      // Активуємо вкладку Deposit
        //            DepositTab.Click();
        //
        //          // Чекаємо поле для введення та вводимо суму через JS
        //        var amountInput = AmountInput;
        //       string script = @"
        //          arguments[0].value = arguments[1];
        //          arguments[0].dispatchEvent(new Event('input'));
        //         arguments[0].dispatchEvent(new Event('change'));
        //    ";
        //  ((IJavaScriptExecutor)driver).ExecuteScript(script, amountInput, amount);

        //DepositButton.Click();
        //}

        /// <summary>
        /// Робимо депозит — вводимо суму і натискаємо кнопку Deposit.
        /// </summary>
        public void MakeDeposit(string amount)
        {
            // Активуємо вкладку Deposit
            DepositTab.Click();

            // Чекаємо, поки з’явиться поле для введення суми
            var amountInput = AmountInput;

            // Вводимо суму звичайним методом SendKeys
            amountInput.Clear();           // очищаємо, якщо там щось є
            amountInput.SendKeys(amount);  // вводимо суму

            // Натискаємо кнопку "Deposit"
            DepositButton.Click();
        }



        public string GetBalance() { var balanceElement = BalanceLabel; return balanceElement.Text; }


    }
}
