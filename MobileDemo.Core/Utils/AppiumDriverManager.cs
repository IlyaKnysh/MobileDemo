using MobileDemo.Core.Configurations;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;

namespace MobileDemo.Core.Utils
{
    public static class AppiumDriverManager
    {
        private static AppiumDriver _driver;
        private static readonly object _lock = new object();
        private static readonly AppConfig _config;

        static AppiumDriverManager()
        {
            _config = AppConfigLoader.Load();
        }

        public static AppiumDriver GetDriver()
        {
            if (_driver != null)
            {
                return _driver;
            }

            lock (_lock)
            {
                if (_driver == null)
                {
                    _driver = CreateDriver();
                }
            }
            
            return _driver;
        }

        private static AppiumDriver CreateDriver()
        {
            var options = BuildDriverOptions();
            var platform = _config.PlatformName.ToLower();

            if (platform == "android")
            {
                return CreateAndroidDriver(options);
            }
            else if (platform == "ios")
            {
                return CreateIOSDriver(options);
            }

            throw new NotSupportedException($"Platform {_config.PlatformName} is not supported");
        }

        private static AppiumOptions BuildDriverOptions()
        {
            var options = new AppiumOptions();
            
            SetCommonCapabilities(options);
            SetPlatformSpecificCapabilities(options);
            
            return options;
        }

        private static void SetCommonCapabilities(AppiumOptions options)
        {
            options.PlatformName = _config.PlatformName;
            options.DeviceName = _config.DeviceName;
            
            var platform = _config.PlatformName.ToLower();
            options.AutomationName = platform == "android" ? "UiAutomator2" : "XCUITest";
            
            if (!string.IsNullOrEmpty(_config.AppPath) && File.Exists(_config.AppPath))
            {
                options.App = _config.AppPath;
            }
        }

        private static void SetPlatformSpecificCapabilities(AppiumOptions options)
        {
            var platform = _config.PlatformName.ToLower();

            if (platform == "android")
            {
                SetAndroidCapabilities(options);
            }
            else if (platform == "ios")
            {
                SetIOSCapabilities(options);
            }
        }

        private static void SetAndroidCapabilities(AppiumOptions options)
        {
            if (!string.IsNullOrEmpty(_config.AppPackage))
            {
                options.AddAdditionalAppiumOption("appPackage", _config.AppPackage);
            }
            
            if (!string.IsNullOrEmpty(_config.AppActivity))
            {
                options.AddAdditionalAppiumOption("appActivity", _config.AppActivity);
            }
        }

        private static void SetIOSCapabilities(AppiumOptions options)
        {
            if (!string.IsNullOrEmpty(_config.BundleId))
            {
                options.AddAdditionalAppiumOption("bundleId", _config.BundleId);
            }
        }

        private static AndroidDriver CreateAndroidDriver(AppiumOptions options)
        {
            var serverUrl = GetServerUri();
            var timeout = TimeSpan.FromSeconds(30);
            return new AndroidDriver(serverUrl, options, timeout);
        }

        private static IOSDriver CreateIOSDriver(AppiumOptions options)
        {
            var serverUrl = GetServerUri();
            var timeout = TimeSpan.FromSeconds(30);
            return new IOSDriver(serverUrl, options, timeout);
        }

        private static Uri GetServerUri()
        {
            var url = _config.AppiumServerUrl.TrimEnd('/');
            
            // Remove /wd/hub suffix for Appium 2.0+
            if (url.EndsWith("/wd/hub"))
            {
                url = url.Substring(0, url.Length - "/wd/hub".Length);
            }
            
            return new Uri(url);
        }

        public static void QuitDriver()
        {
            lock (_lock)
            {
                if (_driver != null)
                {
                    try
                    {
                        _driver.Quit();
                    }
                    catch (Exception)
                    {
                        // Ignore errors during quit
                    }
                    finally
                    {
                        _driver = null;
                    }
                }
            }
        }
    }
}
