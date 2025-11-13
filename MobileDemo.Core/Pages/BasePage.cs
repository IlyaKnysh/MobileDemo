using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using MobileDemo.Core.Utils;
using System;

namespace MobileDemo.Core.Pages
{
    /// <summary>
    /// Base page class that provides common element interactions
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver _driver;

        protected BasePage(IWebDriver driver)
        {
            _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        }

        // Element interaction methods
        
        protected void Click(IWebElement element)
        {
            try
            {
                element.Click();
            }
            catch (Exception)
            {
                // Retry with wait
                System.Threading.Thread.Sleep(500);
                element.Click();
            }
        }

        protected void SendKeys(IWebElement element, string text)
        {
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(IWebElement element)
        {
            return element.Text;
        }

        protected bool IsDisplayed(IWebElement element)
        {
            try
            {
                return element.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        protected bool IsEnabled(IWebElement element)
        {
            try
            {
                return element.Enabled;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        protected void WaitForElement(By locator, int timeoutSeconds = 10)
        {
            _driver.WaitForElementVisible(locator, timeoutSeconds);
        }

        protected IWebElement FindElement(By locator)
        {
            return _driver.FindElement(locator);
        }

        protected IReadOnlyCollection<IWebElement> FindElements(By locator)
        {
            return _driver.FindElements(locator);
        }
    }
}
