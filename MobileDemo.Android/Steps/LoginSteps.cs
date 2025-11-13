using MobileDemo.Android.Pages;
using MobileDemo.Core.Pages;
using MobileDemo.Core.Steps.ConcreteSteps;
using OpenQA.Selenium;

namespace MobileDemo.Android.Steps
{
    public class LoginSteps : BaseLoginSteps
    {
        private readonly LoginPage _loginPage;

        public LoginSteps(IWebDriver driver) : base(driver)
        {
            _loginPage = new LoginPage(driver);
        }

        // Provide Android-specific page to base class
        protected override BaseLoginPage LoginPage => _loginPage;

        // Android-specific business logic only (if needed)
        // Example: public void LoginWithBiometrics() { ... }
    }
}
