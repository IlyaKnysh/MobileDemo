using MobileDemo.Core.Attributes;
using MobileDemo.Core.Pages;
using MobileDemo.Core.Steps.ISteps;
using OpenQA.Selenium;
using System;

namespace MobileDemo.Core.Steps.ConcreteSteps
{
    /// <summary>
    /// Base login steps with common business logic
    /// Derived classes must provide platform-specific page instances
    /// </summary>
    public abstract class BaseLoginSteps : ILoginSteps
    {
        protected readonly IWebDriver Driver;

        protected BaseLoginSteps(IWebDriver driver)
        {
            Driver = driver;
        }

        // Abstract property - platform-specific pages must be provided
        protected abstract BaseLoginPage LoginPage { get; }

        // Business logic methods - Step attribute is on the interface
        public virtual void Login(string username, string password)
        {
            LoginPage.EnterUsername(username);
            LoginPage.EnterPassword(password);
            LoginPage.ClickLogin();
        }

        // Add more complex business logic here if needed
        // For example: login with validation, login with remember me, etc.
    }
}
