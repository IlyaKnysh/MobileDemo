using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MobileDemo.Core.Utils
{
    public static class ElementHelper
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);

        public static IWebElement GetElement(this IWebDriver driver, By locator, int timeoutInSeconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(d => d.FindElement(locator));
        }
    }
}
