using MobileDemo.Core.Pages;
using MobileDemo.Core.Steps.ConcreteSteps;
using MobileDemo.IOS.Pages;
using OpenQA.Selenium;

namespace MobileDemo.IOS.Steps
{
    public class LoginSteps : BaseLoginSteps
    {
        private readonly LoginPage _loginPage;

        public LoginSteps(IWebDriver driver) : base(driver)
        {
            _loginPage = new LoginPage(driver);
        }

        // Provide iOS-specific page to base class
        protected override BaseLoginPage LoginPage => _loginPage;

        // iOS-specific business logic only (if needed)
        // Example: public void LoginWithFaceID() { ... }
    }
}
