using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MobileDemo.Core.Utils
{
    public static class WaitHelpers
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan DefaultPollingInterval = TimeSpan.FromMilliseconds(500);

        public static IWebElement WaitForElementVisible(this IWebDriver driver, By locator, int timeoutSeconds = 30)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds))
            {
                PollingInterval = DefaultPollingInterval
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed ? element : null;
            });
        }

        public static IWebElement WaitForElementClickable(this IWebDriver driver, By locator, int timeoutSeconds = 30)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds))
            {
                PollingInterval = DefaultPollingInterval
            };
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            });
        }

        public static bool WaitForElementToDisappear(this IWebDriver driver, By locator, int timeoutSeconds = 10)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds))
                {
                    PollingInterval = DefaultPollingInterval
                };
                return wait.Until(d =>
                {
                    try
                    {
                        var elements = d.FindElements(locator);
                        return elements.Count == 0 || !elements[0].Displayed;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public static void WaitForPageLoad(this IWebDriver driver, int timeoutSeconds = 30)
        {
            // For mobile apps, wait for page load is typically not applicable
            // This is a placeholder that can be customized based on app-specific indicators
            System.Threading.Thread.Sleep(1000); // Basic wait, adjust as needed
        }

        public static bool WaitForCondition(this IWebDriver driver, Func<IWebDriver, bool> condition, int timeoutSeconds = 30)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds))
                {
                    PollingInterval = DefaultPollingInterval
                };
                return wait.Until(condition);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }
    }
}
