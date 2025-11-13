using OpenQA.Selenium;

namespace MobileDemo.Core.Pages
{
    /// <summary>
    /// Base login page that defines common login interactions
    /// Derived classes must declare platform-specific element locators
    /// </summary>
    public abstract class BaseLoginPage : BasePage
    {
        protected BaseLoginPage(IWebDriver driver) : base(driver)
        {
        }

        // Abstract element properties - must be implemented by derived classes
        protected abstract IWebElement UsernameField { get; }
        protected abstract IWebElement PasswordField { get; }
        protected abstract IWebElement LoginButton { get; }

        // Common login interactions using base methods
        public void EnterUsername(string username)
        {
            SendKeys(UsernameField, username);
        }

        public void EnterPassword(string password)
        {
            SendKeys(PasswordField, password);
        }

        public void ClickLogin()
        {
            Click(LoginButton);
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }

        public bool IsLoginButtonDisplayed()
        {
            return IsDisplayed(LoginButton);
        }

        public bool IsLoginButtonEnabled()
        {
            return IsEnabled(LoginButton);
        }
    }
}
