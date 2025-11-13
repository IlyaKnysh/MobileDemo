using System;
using System.IO;
using System.Threading.Tasks;
using MobileDemo.Core.Configurations;
using MobileDemo.Core.DependencyInjection;
using MobileDemo.Core.Interceptors;
using MobileDemo.Core.Reporting;
using MobileDemo.Core.Steps.ISteps;
using MobileDemo.Core.Utils;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

namespace MobileDemo.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.Fixtures)]
    public abstract class BaseTest : IDisposable
    {
        private AppiumServerManager _appiumServerManager;
        private bool _disposed;
        private IWebDriver _driver;
        private AppConfig _config;
        private IServiceProvider _serviceProvider;
        private bool _isInitialized = false;

        private static readonly object _globalInitializationLock = new object();

        [OneTimeSetUp]
        public async Task OneTimeSetup()
        {
            try
            {
                Logger.Info("Starting test setup...");
                
                _config = LoadConfiguration();
                await InitializeAppiumServerAsync();
                InitializeDependencyContainer();
                RegisterServices();
                
                Logger.Info("Test setup completed successfully");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "OneTimeSetup failed");
                await TakeScreenshotAsync("OneTimeSetup_Failure");
                throw;
            }
        }

        private AppConfig LoadConfiguration()
        {
            var config = AppConfigLoader.Load();
            Logger.Info($"Configuration loaded for platform: {config.PlatformName}");
            return config;
        }

        private async Task InitializeAppiumServerAsync()
        {
            _appiumServerManager = new AppiumServerManager(serverUrl: _config.AppiumServerUrl);
            Logger.Info($"Starting Appium server at: {_config.AppiumServerUrl}");
            
            await _appiumServerManager.EnsureServerStartedAsync();
            await Task.Delay(2000);
            
            Logger.Info("Appium server is ready");
        }

        private void InitializeDependencyContainer()
        {
            lock (_globalInitializationLock)
            {
                Logger.Info("Initializing dependency container...");
                DependencyContainer.Initialize();
            }
        }

        private void RegisterServices()
        {
            if (_isInitialized) return;
            
            RegisterWebDriver();
            RegisterPlatformSteps();
            
            _serviceProvider = DependencyContainer.ServiceProvider;
            _isInitialized = true;
        }

        private void RegisterWebDriver()
        {
            Logger.Info("Registering WebDriver factory...");
            DependencyContainer.RegisterSingleton<IWebDriver>(() =>
            {
                if (_driver == null)
                {
                    Logger.Info("Creating WebDriver instance...");
                    _driver = AppiumDriverManager.GetDriver();
                }
                return _driver;
            });
        }

        private void RegisterPlatformSteps()
        {
            Logger.Info($"Registering steps for platform: {_config.PlatformName}");
            
            if (_config.PlatformName.Equals("Android", StringComparison.OrdinalIgnoreCase))
            {
                RegisterStepsWithLogging<ILoginSteps, Android.Steps.LoginSteps>();
                // Add more Android steps here
            }
            else if (_config.PlatformName.Equals("iOS", StringComparison.OrdinalIgnoreCase))
            {
                RegisterStepsWithLogging<ILoginSteps, IOS.Steps.LoginSteps>();
                // Add more iOS steps here
            }
            
            Logger.Info($"Steps registered for {_config.PlatformName}");
        }

        private void RegisterStepsWithLogging<TInterface, TImplementation>() 
            where TInterface : class 
            where TImplementation : class, TInterface
        {
            DependencyContainer.RegisterTransient<TInterface>(sp =>
            {
                var driver = sp.GetRequiredService<IWebDriver>();
                var instance = (TImplementation)Activator.CreateInstance(typeof(TImplementation), driver);
                var proxy = StepLoggingInterceptor<TInterface>.Create(instance);
                
                Logger.Info($"Created proxy for {typeof(TInterface).Name} with implementation {typeof(TImplementation).Name}");
                
                return proxy;
            });
        }

        /// <summary>
        /// Gets the service provider instance.
        /// </summary>
        protected IServiceProvider ServiceProvider => _serviceProvider ?? 
            throw new InvalidOperationException("Service provider is not initialized. Make sure OneTimeSetup has completed successfully.");
            
        [SetUp]
        public void Setup()
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var testDescription = TestContext.CurrentContext.Test.FullName;
            
            ExtentTestManager.CreateTest(testName, testDescription);
            ExtentTestManager.LogInfo($"Starting test: {testName}");
            ExtentTestManager.LogInfo($"Platform: {_config.PlatformName}");
            ExtentTestManager.LogInfo($"Device: {_config.DeviceName}");
        }

        [TearDown]
        public async Task TearDown()
        {
            try
            {
                await CaptureScreenshotOnFailureAsync();
                await ResetAppStateAsync();
                FinalizeTestReport();
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error in TearDown");
                try
                {
                    ExtentTestManager.LogFail(ex, "Error in TearDown");
                }
                catch
                {
                    // Ignore if test context is already removed
                }
            }
            finally
            {
                ExtentTestManager.RemoveTest();
            }
        }

        private async Task CaptureScreenshotOnFailureAsync()
        {
            if (!ExtentTestManager.HasTest())
            {
                Logger.Warning("No test context found for screenshot capture");
                return;
            }

            var testStatus = TestContext.CurrentContext.Result.Outcome.Status;
            var testName = TestContext.CurrentContext.Test.Name;

            if (testStatus == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                ExtentTestManager.LogFail("Test failed");
                var screenshotPath = await TakeScreenshotAsync($"{testName}_Failure");
                if (!string.IsNullOrEmpty(screenshotPath))
                {
                    ExtentTestManager.AttachScreenshot(screenshotPath, "Failure Screenshot");
                }
            }
            else if (testStatus == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                ExtentTestManager.LogPass("Test passed successfully");
            }
            else if (testStatus == NUnit.Framework.Interfaces.TestStatus.Skipped)
            {
                ExtentTestManager.LogSkip("Test skipped");
            }
        }

        private void FinalizeTestReport()
        {
            if (!ExtentTestManager.HasTest())
            {
                Logger.Warning("No test context found for report finalization");
                return;
            }

            var testStatus = TestContext.CurrentContext.Result.Outcome.Status;
            var message = TestContext.CurrentContext.Result.Message;

            if (!string.IsNullOrEmpty(message))
            {
                ExtentTestManager.LogInfo($"Result message: {message}");
            }

            ExtentTestManager.LogInfo($"Test completed with status: {testStatus}");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            try
            {
                Logger.Info("Starting test teardown...");
                
                CleanupResources();
                ExtentReportManager.FlushReport();
                
                Logger.Info("Test teardown completed");
                Logger.Info($"Test report: {ExtentReportManager.GetReportPath()}");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error in OneTimeTearDown");
            }
        }

        private void CleanupResources()
        {
            _appiumServerManager?.Dispose();
            
            if (DependencyContainer.ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private async Task<string> TakeScreenshotAsync(string prefix)
        {
            try
            {
                var driver = DependencyContainer.Resolve<IWebDriver>();
                if (driver is ITakesScreenshot takesScreenshot)
                {
                    var screenshot = takesScreenshot.GetScreenshot();
                    
                    // Sanitize filename - remove invalid characters for Windows
                    var sanitizedPrefix = SanitizeFileName(prefix);
                    var fileName = $"{sanitizedPrefix}_{DateTime.Now:yyyyMMddHHmmss}.png";
                    
                    // Save screenshots in TestReports/Screenshots folder (same parent as HTML report)
                    var reportBaseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestReports");
                    var screenshotDir = Path.Combine(reportBaseDir, "Screenshots");
                    Directory.CreateDirectory(screenshotDir);
                    
                    var screenshotPath = Path.Combine(screenshotDir, fileName);
                    screenshot.SaveAsFile(screenshotPath);
                    
                    TestContext.AddTestAttachment(screenshotPath, $"Screenshot: {prefix}");
                    Logger.Info($"Screenshot saved: {screenshotPath}");
                    
                    return screenshotPath;
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to take screenshot");
            }
            
            return null;
        }

        private string SanitizeFileName(string fileName)
        {
            // Remove or replace invalid filename characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
            
            // Also replace some problematic characters that might not be in the invalid list
            sanitized = sanitized.Replace("\"", "").Replace("(", "_").Replace(")", "_").Replace(",", "_");
            
            return sanitized;
        }

        private async Task ResetAppStateAsync()
        {
            try
            {
                var driver = DependencyContainer.Resolve<IWebDriver>();
                if (driver == null) return;

                Logger.Info("Resetting app state...");
                
                // For mobile apps, simply restart the app or navigate to home
                if (driver is AppiumDriver appiumDriver)
                {
                    // Terminate and relaunch app
                    appiumDriver.TerminateApp(_config.AppPackage ?? _config.BundleId);
                    await Task.Delay(500);
                    appiumDriver.ActivateApp(_config.AppPackage ?? _config.BundleId);
                    Logger.Info("App restarted");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error resetting app state");
            }
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                try
                {
                    _appiumServerManager?.Dispose();
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Error disposing AppiumServerManager");
                }
            }

            _disposed = true;
        }

        protected static AppConfig LoadAppConfig()
        {
            return AppConfigLoader.Load();
        }
    }
}
