# 📱 MobileDemo - Mobile Automation Framework

A cross-platform mobile automation framework built with .NET, Appium, and Selenium for Android and iOS applications.

## 🏗️ Architecture

**3-Layer Pattern:**
1. **Page Layer** - Element locators and UI interactions
2. **Step Layer** - Business logic and test workflows
3. **Test Layer** - Test scenarios using business steps only

---

## 🚀 Features

- ✅ **Cross-platform** - Android & iOS support
- ✅ **3-Layer Architecture** - Pages → Steps → Tests
- ✅ **Page Object Model** - Clean, maintainable test structure
- ✅ **Dependency Injection** - Microsoft.Extensions.DependencyInjection
- ✅ **Parallel Execution** - Run tests in parallel
- ✅ **Automatic Server Management** - Appium server lifecycle management during local development
- ✅ **Mobile Gestures** - Swipe, scroll, tap helpers
- ✅ **Smart Waits** - Explicit wait utilities
- ✅ **Unified Logging** - Console logging with timestamps
- ✅ **Retry Logic** - Handle flaky tests

---

## 📋 Prerequisites

### Required Software
- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js** (v16+) - [Download](https://nodejs.org/)
- **Appium 2.0** - Install via npm: `npm install -g appium`
- **Android Studio** (for Android) - [Download](https://developer.android.com/studio)
- **Xcode** (for iOS, Mac only) - [Download](https://developer.apple.com/xcode/)

### Android Setup
1. Install Android Studio
2. Set up Android SDK (API 30+)
3. Create an Android Virtual Device (AVD)
4. Install Appium UiAutomator2 Driver:
   ```bash
   appium driver install uiautomator2
   ```

### iOS Setup (Mac only)
1. Install Xcode
2. Install iOS Simulator
3. Install Appium XCUITest Driver:
   ```bash
   appium driver install xcuitest
   ```

---

## 🛠️ Installation

### 1. Clone the Repository
```bash
git clone https://github.com/your-org/MobileDemo.git
cd MobileDemo
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Build the Solution
```bash
dotnet build
```

### 4. Configure Test Settings
Edit `MobileDemo.Tests/appsettings.json`:

```json
{
  "AppConfig": {
    "PlatformName": "Android",
    "DeviceName": "emulator-5554",
    "PlatformVersion": "14.0",
    "AppPackage": "your.app.package",
    "AppActivity": "your.app.MainActivity",
    "AppiumServerUrl": "http://127.0.0.1:4723",
    "ImplicitWaitTimeout": 10,
    "DefaultWaitTimeout": 30
  }
}
```

---

## 🏃 Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~LoginTests.SuccessfulLoginTest"
```

### Run Tests by Category
```bash
dotnet test --filter "Category=Smoke"
```

### Run Tests in Parallel
```bash
dotnet test -- NUnit.NumberOfTestWorkers=3
```

### Generate Test Report
```bash
dotnet test --logger "trx;LogFileName=test-results.trx"
```

---

## 📁 Project Structure

```
MobileDemo/
├── MobileDemo.Core/          # Core framework components
│   ├── Configurations/               # Configuration models
│   │   └── AppConfig.cs
│   ├── DependencyInjection/          # DI container
│   │   └── DependencyContainer.cs
│   ├── Pages/                        # Base page objects
│   │   ├── BasePage.cs              # Element interactions
│   │   └── BaseLoginPage.cs         # Login page abstraction
│   ├── Steps/                        # Base step definitions
│   │   ├── BaseSteps.cs
│   │   ├── BaseLoginSteps.cs        # Login business logic
│   │   └── ILoginSteps.cs
│   └── Utils/                        # Utility classes
│       ├── AppiumDriverManager.cs   # Driver creation
│       ├── AppiumServerManager.cs   # Server management
│       ├── Logger.cs                # Unified logging
│       ├── WaitHelpers.cs           # Wait utilities
│       ├── MobileGestureHelpers.cs  # Gesture helpers
│       └── RetryHelper.cs           # Retry logic
│
├── MobileDemo.Android/       # Android-specific implementation
│   ├── Pages/
│   │   └── LoginPage.cs             # Android element locators
│   └── Steps/
│       └── LoginSteps.cs            # Android-specific steps
│
├── MobileDemo.IOS/           # iOS-specific implementation
│   ├── Pages/
│   │   └── LoginPage.cs             # iOS element locators
│   └── Steps/
│       └── LoginSteps.cs            # iOS-specific steps
│
├── MobileDemo.Tests/         # Test cases
│   ├── BaseTest.cs                  # Base test fixture
│   ├── LoginTests.cs                # Login test scenarios
│   └── appsettings.json             # Test configuration
│
├── .gitignore
└── README.md                         # This file
```

---

## 🏗️ Architecture Details

### **3-Layer Pattern**

#### **1. Page Layer** (UI Interactions)
- **BasePage** - Provides common element interaction methods
- **Base[Feature]Page** - Defines abstract element properties
- **Platform Pages** - Declares platform-specific element locators

**Example:**
```csharp
// Core: BaseLoginPage.cs
public abstract class BaseLoginPage : BasePage
{
    protected abstract IWebElement UsernameField { get; }
    protected abstract IWebElement PasswordField { get; }
    protected abstract IWebElement LoginButton { get; }

    public void EnterUsername(string username) => SendKeys(UsernameField, username);
    public void EnterPassword(string password) => SendKeys(PasswordField, password);
    public void ClickLogin() => Click(LoginButton);
}

// Android: LoginPage.cs
public class LoginPage : BaseLoginPage
{
    protected override IWebElement UsernameField => 
        _driver.FindElement(By.Id("com.example.app:id/username"));
    protected override IWebElement PasswordField => 
        _driver.FindElement(By.Id("com.example.app:id/password"));
    protected override IWebElement LoginButton => 
        _driver.FindElement(By.Id("com.example.app:id/login_button"));
}
```

#### **2. Step Layer** (Business Logic)
- **BaseSteps** - Common step utilities
- **Base[Feature]Steps** - Business logic using pages
- **Platform Steps** - Provide platform-specific pages

**Example:**
```csharp
// Core: BaseLoginSteps.cs
public abstract class BaseLoginSteps : BaseSteps, ILoginSteps
{
    protected abstract BaseLoginPage LoginPage { get; }

    public void Login(string username, string password)
    {
        LoginPage.Login(username, password);
    }
}

// Android: LoginSteps.cs
public class LoginSteps : BaseLoginSteps
{
    private readonly LoginPage _loginPage;

    public LoginSteps(IWebDriver driver) : base(driver)
    {
        _loginPage = new LoginPage(driver);
    }

    protected override BaseLoginPage LoginPage => _loginPage;
}
```

#### **3. Test Layer** (Test Scenarios)
- **BaseTest** - Test setup and teardown
- **Test Classes** - Test scenarios using steps only

**Example:**
```csharp
[TestFixture]
public class LoginTests : BaseTest
{
    private ILoginSteps _loginSteps;

    [SetUp]
    public void TestSetup()
    {
        _loginSteps = ServiceProvider.GetRequiredService<ILoginSteps>();
    }

    [Test]
    public void SuccessfulLoginTest()
    {
        // Use ONLY business steps - NO page interactions!
        _loginSteps.Login("testuser", "password123");
        
        // Assertions
        Assert.That(/* verify login success */);
    }
}
```

---

## ⚠️ **CRITICAL RULES**

### ✅ **DO - Test Layer**
- ✅ Use **ONLY business steps** from the Step Layer
- ✅ Resolve steps via Dependency Injection
- ✅ Focus on test scenarios and assertions
- ✅ Keep tests readable and maintainable

### ❌ **DON'T - Test Layer**
- ❌ **NEVER** interact with pages directly
- ❌ **NEVER** use `driver.FindElement()` in tests
- ❌ **NEVER** call page methods from tests
- ❌ **NEVER** put business logic in tests

**❌ BAD Example:**
```csharp
[Test]
public void BadTest()
{
    // WRONG! Direct page interaction
    var loginPage = new LoginPage(driver);
    loginPage.EnterUsername("user");
    loginPage.EnterPassword("pass");
    loginPage.ClickLogin();
}
```

**✅ GOOD Example:**
```csharp
[Test]
public void GoodTest()
{
    // CORRECT! Using business steps
    _loginSteps.Login("user", "pass");
}
```

---

## 🔧 Registering Step Classes

### **In BaseTest.cs**

Step classes must be registered in `RegisterPlatformSteps()` method with automatic logging:

```csharp
private void RegisterPlatformSteps()
{
    Logger.Info($"Registering steps for platform: {_config.PlatformName}");
    
    if (_config.PlatformName.Equals("Android", StringComparison.OrdinalIgnoreCase))
    {
        // Register Android steps with automatic logging interceptor
        RegisterStepsWithLogging<ILoginSteps, Android.Steps.LoginSteps>();
        RegisterStepsWithLogging<IDashboardSteps, Android.Steps.DashboardSteps>();
        // Add more Android steps here
    }
    else if (_config.PlatformName.Equals("iOS", StringComparison.OrdinalIgnoreCase))
    {
        // Register iOS steps with automatic logging interceptor
        RegisterStepsWithLogging<ILoginSteps, IOS.Steps.LoginSteps>();
        RegisterStepsWithLogging<IDashboardSteps, IOS.Steps.DashboardSteps>();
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
        return proxy;
    });
}
```

**Key Points:**
- ✅ Use `RegisterStepsWithLogging<TInterface, TImplementation>()` for automatic step logging
- ✅ Creates a proxy that intercepts method calls and logs steps automatically
- ✅ Reads `[Step]` attributes from interface methods
- ✅ Logs step descriptions and arguments to ExtentReports

### **Adding New Step Classes with [Step] Attribute**

#### **1. Create interface with [Step] attributes:**
```csharp
// Core/Steps/ISteps/IDashboardSteps.cs
using MobileDemo.Core.Attributes;

public interface IDashboardSteps
{
    [Step("Navigate to settings page")]
    void NavigateToSettings();
    
    [Step("Logout from the application")]
    void Logout();
    
    [Step("Create new task")]
    void CreateTask(string title, string description);
}
```

**⚠️ IMPORTANT:** 
- ✅ Put `[Step]` attribute on **interface methods** (not implementation)
- ✅ Attribute will be intercepted by `DispatchProxy` for automatic logging
- ✅ Arguments are automatically logged (sensitive data like passwords are masked)

#### **2. Create base steps in Core:**
```csharp
// Core/Steps/ConcreteSteps/BaseDashboardSteps.cs
public abstract class BaseDashboardSteps : IDashboardSteps
{
    protected readonly IWebDriver Driver;
    
    protected BaseDashboardSteps(IWebDriver driver)
    {
        Driver = driver;
    }

    protected abstract BaseDashboardPage DashboardPage { get; }

    // No [Step] attribute needed here - it's on the interface
    public void NavigateToSettings()
    {
        DashboardPage.OpenSettings();
    }

    public void Logout()
    {
        DashboardPage.ClickLogout();
    }
    
    public void CreateTask(string title, string description)
    {
        DashboardPage.ClickNewTask();
        DashboardPage.EnterTitle(title);
        DashboardPage.EnterDescription(description);
        DashboardPage.ClickSave();
    }
}
```

3. **Implement platform-specific steps:**
```csharp
// Android/Steps/DashboardSteps.cs
public class DashboardSteps : BaseDashboardSteps
{
    private readonly DashboardPage _dashboardPage;

    public DashboardSteps(IWebDriver driver) : base(driver)
    {
        _dashboardPage = new DashboardPage(driver);
    }

    protected override BaseDashboardPage DashboardPage => _dashboardPage;
}
```

4. **Register in BaseTest:**
```csharp
DependencyContainer.RegisterTransient<Core.Steps.IDashboardSteps, Android.Steps.DashboardSteps>();
```

5. **Use in tests:**
```csharp
private IDashboardSteps _dashboardSteps;

[SetUp]
public void TestSetup()
{
    _dashboardSteps = ServiceProvider.GetRequiredService<IDashboardSteps>();
}

[Test]
public void LogoutTest()
{
    _dashboardSteps.Logout();
}
```

---

## 📝 Writing Tests

### Test Example with Logging
```csharp
[Test]
public void LoginTest()
{
    Logger.Info("Starting login test");
    
    // Use business steps
    _loginSteps.Login("testuser", "password123");
    
    // Assertions
    Assert.That(/* verify success */);
    
    Logger.Info("Login test completed");
}
```

### Logging in Framework
```csharp
// Available log levels
Logger.Info("Information message");
Logger.Debug("Debug message");
Logger.Warning("Warning message");
Logger.Error("Error message");
Logger.Error(exception, "Error with exception");

// Output format: [12:34:56.789] [INFO] Information message
```

---

## 🔧 Configuration

### Environment-Specific Configuration
Create multiple config files:
- `appsettings.json` - Default
- `appsettings.Development.json` - Dev environment
- `appsettings.Staging.json` - Staging environment

Load based on environment variable:
```bash
export ASPNETCORE_ENVIRONMENT=Development
dotnet test
```

### Supported Configuration Options
```json
{
  "AppConfig": {
    "PlatformName": "Android | iOS",
    "DeviceName": "Device name or UDID",
    "PlatformVersion": "OS version",
    "AppPackage": "Android app package",
    "AppActivity": "Android main activity",
    "BundleId": "iOS bundle identifier",
    "AppPath": "Path to .apk or .app file",
    "AppiumServerUrl": "Appium server URL",
    "ImplicitWaitTimeout": 10,
    "DefaultWaitTimeout": 30
  }
}
```

---

## 📊 Test Reporting

### **ExtentReports Integration**

The framework automatically generates detailed HTML reports with:
- ✅ Test execution timeline
- ✅ Pass/Fail/Skip status
- ✅ Screenshots on failure
- ✅ Step-by-step execution logs
- ✅ System information
- ✅ Dark theme UI

**Report Location:**
```
MobileDemo.Tests/bin/Debug/net9.0/TestReports/TestReport_[timestamp].html
```

### **Step Attribute - Automatic Logging** 🏷️

The `[Step]` attribute enables automatic logging of method execution with arguments. **Place the attribute on interface methods**, not implementations.

#### **How It Works**

```csharp
// 1. Define interface with [Step] attribute
using MobileDemo.Core.Attributes;

public interface ILoginSteps
{
    [Step("Login to the application")]  // ✅ Attribute on interface
    void Login(string username, string password);
}

// 2. Implement without attribute
public abstract class BaseLoginSteps : ILoginSteps
{
    public virtual void Login(string username, string password)  // No attribute needed
    {
        LoginPage.EnterUsername(username);
        LoginPage.EnterPassword(password);
        LoginPage.ClickLogin();
    }
}

// 3. Register with logging interceptor
RegisterStepsWithLogging<ILoginSteps, Android.Steps.LoginSteps>();
```

#### **Report Output**

When you call `_loginSteps.Login("testuser", "mypassword")`:

```
📝 Login to the application
  ▸ username: "testuser"
  ▸ password: "****"
✓ Step completed: Login to the application
```

#### **Why Interface?**

The framework uses `DispatchProxy` to intercept method calls:
- ✅ `DispatchProxy` only intercepts **interface methods**
- ✅ Attribute must be on the **interface**, not the class
- ✅ Registration creates a proxy that wraps the implementation
- ✅ Proxy reads the attribute and logs automatically

### **Step Attribute Features**

#### **Automatic Argument Logging**

All method arguments are automatically logged:

```csharp
public interface ITaskSteps
{
    [Step("Create new task")]
    void CreateTask(string title, string description, string priority);
}
```

**Report shows:**
```
📝 Create new task
  ▸ title: "My Task"
  ▸ description: "Task description"
  ▸ priority: "High"
✓ Step completed: Create new task
```

#### **Sensitive Data Masking**

Parameters with sensitive names are automatically masked:

```csharp
public interface ISecuritySteps
{
    [Step("Change user password")]
    void ChangePassword(string oldPassword, string newPassword);
    
    [Step("Set API credentials")]
    void SetApiCredentials(string apiKey, string secretToken);
}
```

**Masked keywords:** `password`, `secret`, `token`, `key`

**Report shows:**
```
📝 Change user password
  ▸ oldPassword: "****"
  ▸ newPassword: "****"
✓ Step completed: Change user password
```

#### **Disable Argument Logging**

```csharp
public interface INavigationSteps
{
    [Step("Navigate to dashboard", LogArguments = false)]
    void NavigateToDashboard();
}
```

#### **Automatic Success/Failure Logging**

The interceptor automatically logs step outcomes:

**On Success:**
```
✓ Step completed: Login to the application
```

**On Failure:**
```
✗ Step failed: Login to the application
  Exception: Element not found: login_button
  Stack trace: ...
```

---

### **Step Attribute Best Practices**

#### ✅ **DO**
```csharp
// ✅ Put [Step] on interface
public interface ILoginSteps
{
    [Step("Login to the application")]
    void Login(string username, string password);
}

// ✅ Implement without attribute
public class BaseLoginSteps : ILoginSteps
{
    public void Login(string username, string password) { }
}

// ✅ Register with interceptor
RegisterStepsWithLogging<ILoginSteps, LoginSteps>();
```

#### ❌ **DON'T**
```csharp
// ❌ Don't put [Step] on implementation
public class BaseLoginSteps : ILoginSteps
{
    [Step("Login")]  // Won't work!
    public void Login(string username, string password) { }
}

// ❌ Don't register without interceptor
DependencyContainer.RegisterTransient<ILoginSteps, LoginSteps>();  // No logging!
```

---

### **Complete Step Example**

```csharp
// 1. Interface with attributes
public interface IUserSteps
{
    [Step("Register new user")]
    void RegisterUser(string username, string email, string password);
    
    [Step("Update user profile")]
    void UpdateProfile(string firstName, string lastName, int age);
    
    [Step("Delete user account")]
    void DeleteAccount(string password);
}

// 2. Base implementation
public abstract class BaseUserSteps : IUserSteps
{
    protected readonly IWebDriver Driver;
    protected abstract BaseUserPage UserPage { get; }
    
    public void RegisterUser(string username, string email, string password)
    {
        UserPage.EnterUsername(username);
        UserPage.EnterEmail(email);
        UserPage.EnterPassword(password);
        UserPage.ClickRegister();
    }
    
    public void UpdateProfile(string firstName, string lastName, int age)
    {
        UserPage.EnterFirstName(firstName);
        UserPage.EnterLastName(lastName);
        UserPage.EnterAge(age);
        UserPage.ClickSave();
    }
    
    public void DeleteAccount(string password)
    {
        UserPage.ClickDeleteAccount();
        UserPage.ConfirmPassword(password);
        UserPage.ClickConfirm();
    }
}

// 3. Platform-specific implementation
public class UserSteps : BaseUserSteps
{
    private readonly UserPage _userPage;
    
    public UserSteps(IWebDriver driver)
    {
        Driver = driver;
        _userPage = new UserPage(driver);
    }
    
    protected override BaseUserPage UserPage => _userPage;
}

// 4. Register in BaseTest
RegisterStepsWithLogging<IUserSteps, Android.Steps.UserSteps>();

// 5. Use in tests
[Test]
public void RegisterUserTest()
{
    _userSteps.RegisterUser("john_doe", "john@example.com", "SecurePass123");
    // Report shows all arguments with password masked
}
```

### **Screenshots**

Screenshots are automatically:
- Captured on test failure
- Attached to the HTML report
- Saved to `Screenshots/` directory
- Added to NUnit test attachments

---

## 🔄 Azure DevOps Integration

### **Pipeline Setup**

1. **Add `azure-pipelines.yml` to your repository**
2. **Create new pipeline in Azure DevOps**
3. **Select existing YAML file**
4. **Configure variables if needed**

### **Pipeline Features**

- ✅ **Build Stage** - Compiles solution
- ✅ **Test Stage** - Runs tests with Appium
- ✅ **Report Stage** - Publishes test reports
- ✅ **Artifacts** - Test reports, screenshots, logs

### **Pipeline Stages**

#### **1. Build**
- Installs .NET 9.0 SDK
- Restores NuGet packages
- Builds solution
- Publishes build artifacts

#### **2. Test**
- Installs Node.js and Appium
- Starts Appium server
- Runs mobile tests
- Publishes test results (TRX format)
- Collects ExtentReports HTML
- Captures screenshots
- Saves Appium logs

#### **3. Report**
- Downloads test artifacts
- Generates summary
- Makes reports available for download

### **Viewing Reports in Azure DevOps**

1. **Test Results Tab** - View NUnit test results
2. **Artifacts** - Download `TestReports` artifact
3. **Open HTML Report** - View detailed ExtentReport
4. **Screenshots** - Available in TestReports/Screenshots

### **Pipeline Variables**

```yaml
variables:
  buildConfiguration: 'Release'
  testResultsDirectory: '$(Build.ArtifactStagingDirectory)/TestResults'
  reportDirectory: '$(Build.ArtifactStagingDirectory)/TestReports'
```

### **Running Pipeline**

```bash
# Trigger on commit to main/develop
git push origin main

# Or trigger manually in Azure DevOps UI
```

### **Customizing Pipeline**

**Add iOS Tests:**
```yaml
- job: iOSTests
  displayName: 'iOS Tests'
  pool:
    vmImage: 'macOS-latest'
  steps:
    # Similar to Android but with xcuitest driver
```

**Add Environment Variables:**
```yaml
- script: |
    export ASPNETCORE_ENVIRONMENT=Staging
    dotnet test
  displayName: 'Run Tests in Staging'
```

---

## 🐛 Debugging

### Enable Detailed Logging
```bash
export APPIUM_LOG_LEVEL=debug
dotnet test --logger "console;verbosity=detailed"
```

### View Test Execution Logs
Console logs show timestamped messages:
```
[13:40:28.923] [INFO] Creating WebDriver instance...
[13:40:30.199] [INFO] Starting test: LoginTest
```

### Screenshots Location
```
MobileDemo.Tests/bin/Debug/net9.0/Screenshots/
```

### Test Reports Location
```
MobileDemo.Tests/bin/Debug/net9.0/TestReports/
```

---

### Code Style
- Follow C# naming conventions
- Use meaningful variable names
- Add XML documentation for public methods
- Keep methods small and focused

---

## 📊 Best Practices

### ✅ DO
- ✅ Use **ONLY business steps** in tests
- ✅ Follow the 3-layer architecture (Pages → Steps → Tests)
- ✅ Register all step classes in `RegisterPlatformSteps()`
- ✅ Use dependency injection for step resolution
- ✅ Keep tests independent and focused
- ✅ Use meaningful test names
- ✅ Use `Logger` for consistent logging
- ✅ Keep methods atomic and single-responsibility
- ✅ Use property pattern for element declarations

### ❌ DON'T
- ❌ **NEVER** interact with pages directly from tests
- ❌ **NEVER** use `driver.FindElement()` in tests
- ❌ **NEVER** call page methods from tests
- ❌ **NEVER** put business logic in tests
- ❌ Don't hard-code test data
- ❌ Don't use `Thread.Sleep` for synchronization
- ❌ Don't create dependencies between tests
- ❌ Don't duplicate element interaction logic

---

## 🔍 Troubleshooting

### Issue: Appium server won't start
**Solution:**
```bash
# Kill existing Appium processes
taskkill /F /IM node.exe
# Start manually
appium --log-level debug
```

### Issue: Cannot find device
**Solution:**
```bash
# List Android devices
adb devices
# List iOS simulators
xcrun simctl list devices
```

### Issue: Element not found
**Solution:**
- Use explicit waits
- Verify locator strategy
- Check element visibility
- Enable Appium Inspector for debugging

### Issue: Tests are flaky
**Solution:**
- Add retry logic using `RetryHelper`
- Increase wait timeouts
- Use `WaitForElementClickable` instead of direct clicks
- Check for overlaying elements

---

## 📋 Quick Reference

### **Architecture Flow**
```
Test Layer (LoginTests.cs)
    ↓ uses
Step Layer (LoginSteps.cs) 
    ↓ uses
Page Layer (LoginPage.cs)
    ↓ uses
WebDriver (Appium)
```

### **Adding New Feature with [Step] Attribute**
1. Create `I[Feature]Steps` interface with `[Step]` attributes
2. Create `Base[Feature]Steps` implementation (no attributes)
3. Create `Base[Feature]Page` in Core
4. Implement platform-specific pages (Android/iOS)
5. Implement platform-specific steps (Android/iOS)
6. Register with `RegisterStepsWithLogging<IInterface, Implementation>()`
7. Use steps in tests via DI

**Example:**
```csharp
// 1. Interface with [Step]
public interface ILoginSteps
{
    [Step("Login to the application")]
    void Login(string username, string password);
}

// 2. Implementation (no attribute)
public class BaseLoginSteps : ILoginSteps
{
    public void Login(string username, string password) { }
}

// 3. Register with logging
RegisterStepsWithLogging<ILoginSteps, Android.Steps.LoginSteps>();
```

### **Key Files**
- **BaseTest.cs** - Test setup, DI registration
- **DependencyContainer.cs** - DI container
- **Logger.cs** - Unified logging
- **AppiumServerManager.cs** - Server lifecycle
- **AppiumDriverManager.cs** - Driver creation

### **Logging**
```csharp
Logger.Info("message");      // [12:34:56.789] [INFO] message
Logger.Debug("message");     // [12:34:56.789] [DEBUG] message
Logger.Warning("message");   // [12:34:56.789] [WARN] message
Logger.Error("message");     // [12:34:56.789] [ERROR] message
```
