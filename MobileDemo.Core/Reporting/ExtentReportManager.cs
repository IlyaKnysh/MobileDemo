using System;
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using MobileDemo.Core.Utils;

namespace MobileDemo.Core.Reporting
{
    /// <summary>
    /// Manages ExtentReports for test execution reporting
    /// </summary>
    public static class ExtentReportManager
    {
        private static ExtentReports _extent;
        private static readonly object _lock = new object();
        private static string _reportPath;

        public static ExtentReports GetInstance()
        {
            if (_extent != null)
            {
                return _extent;
            }

            lock (_lock)
            {
                if (_extent == null)
                {
                    InitializeReport();
                }
            }

            return _extent;
        }

        private static void InitializeReport()
        {
            var reportDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestReports");
            Directory.CreateDirectory(reportDirectory);

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _reportPath = Path.Combine(reportDirectory, $"TestReport_{timestamp}.html");

            var htmlReporter = new ExtentSparkReporter(_reportPath);
            ConfigureHtmlReporter(htmlReporter);

            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
            SetSystemInfo();

            Logger.Info($"ExtentReport initialized: {_reportPath}");
        }

        private static void ConfigureHtmlReporter(ExtentSparkReporter htmlReporter)
        {
            htmlReporter.Config.DocumentTitle = "IntelliShift Mobile Test Report";
            htmlReporter.Config.ReportName = "Mobile Automation Test Results";
            htmlReporter.Config.Theme = Theme.Dark;
            htmlReporter.Config.TimeStampFormat = "yyyy-MM-dd HH:mm:ss";
            htmlReporter.Config.Encoding = "UTF-8";
        }

        private static void SetSystemInfo()
        {
            _extent.AddSystemInfo("Application", "IntelliShift Mobile");
            _extent.AddSystemInfo("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development");
            _extent.AddSystemInfo("User", Environment.UserName);
            _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            _extent.AddSystemInfo(".NET Version", Environment.Version.ToString());
            _extent.AddSystemInfo("Machine", Environment.MachineName);
        }

        public static void FlushReport()
        {
            lock (_lock)
            {
                if (_extent != null)
                {
                    _extent.Flush();
                    Logger.Info($"ExtentReport flushed: {_reportPath}");
                }
            }
        }

        public static string GetReportPath()
        {
            return _reportPath;
        }
    }
}
