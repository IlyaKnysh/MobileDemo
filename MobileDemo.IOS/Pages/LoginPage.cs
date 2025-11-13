using MobileDemo.Core.Pages;
using OpenQA.Selenium;

namespace MobileDemo.IOS.Pages
{
    /// <summary>
    /// iOS-specific login page with element locators
    /// </summary>
    public class LoginPage : BaseLoginPage
    {
        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        // Element declarations using property pattern with iOS accessibility IDs
        protected override IWebElement UsernameField => _driver.FindElement(By.XPath("//XCUIElementTypeTextField[@name='username']"));
        protected override IWebElement PasswordField => _driver.FindElement(By.XPath("//XCUIElementTypeSecureTextField[@name='password']"));
        protected override IWebElement LoginButton => _driver.FindElement(By.XPath("//XCUIElementTypeButton[@name='loginButton']"));

    }
}
