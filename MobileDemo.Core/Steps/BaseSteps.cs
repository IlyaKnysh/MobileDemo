using MobileDemo.Core.Pages;
using OpenQA.Selenium;
using System;

namespace MobileDemo.Core.Steps
{
    public abstract class BaseSteps
    {
        protected readonly IWebDriver _driver;
        protected BasePage _currentPage;

        protected BaseSteps(IWebDriver driver)
        {
            _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        }

        protected TPage GetPage<TPage>() where TPage : BasePage
        {
            return (TPage)Activator.CreateInstance(typeof(TPage), _driver);
        }
    }
}
