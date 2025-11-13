using MobileDemo.Core.Pages;
using MobileDemo.Core.Utils;
using OpenQA.Selenium;

namespace MobileDemo.Android.Pages
{
    /// <summary>
    /// Android-specific login page with element locators
    /// </summary>
    public class LoginPage : BaseLoginPage
    {
        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        // Element declarations using property pattern
        protected override IWebElement UsernameField => _driver.FindElement(By.Id("com.example.app:id/username"));
        protected override IWebElement PasswordField => _driver.FindElement(By.Id("com.example.app:id/password"));
        protected override IWebElement LoginButton => _driver.FindElement(By.Id("com.example.app:id/login_button"));

    }
}
