using System;
using System.Collections.Concurrent;
using System.Threading;
using AventStack.ExtentReports;
using MobileDemo.Core.Utils;

namespace MobileDemo.Core.Reporting
{
    /// <summary>
    /// Manages ExtentTest instances for parallel test execution
    /// </summary>
    public static class ExtentTestManager
    {
        private static readonly ConcurrentDictionary<int, ExtentTest> _testMap = new();
        private static readonly ConcurrentDictionary<int, ExtentTest> _nodeMap = new();

        public static ExtentTest CreateTest(string testName, string description = "")
        {
            var extent = ExtentReportManager.GetInstance();
            var test = extent.CreateTest(testName, description);
            
            var threadId = Thread.CurrentThread.ManagedThreadId;
            _testMap[threadId] = test;
            
            Logger.Debug($"Created test: {testName} (Thread: {threadId})");
            return test;
        }

        public static ExtentTest GetTest()
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            
            if (_testMap.TryGetValue(threadId, out var test))
            {
                return test;
            }

            throw new InvalidOperationException($"No test found for thread {threadId}. Call CreateTest first.");
        }

        public static bool HasTest()
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            return _testMap.ContainsKey(threadId);
        }

        public static ExtentTest CreateNode(string nodeName, string description = "")
        {
            var test = GetTest();
            var node = test.CreateNode(nodeName, description);
            
            var threadId = Thread.CurrentThread.ManagedThreadId;
            _nodeMap[threadId] = node;
            
            return node;
        }

        public static ExtentTest GetNode()
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            
            if (_nodeMap.TryGetValue(threadId, out var node))
            {
                return node;
            }

            return GetTest();
        }

        public static void LogInfo(string message)
        {
            GetNode().Info(message);
            Logger.Info(message);
        }

        public static void LogPass(string message)
        {
            GetNode().Pass(message);
            Logger.Info($"✓ {message}");
        }

        public static void LogFail(string message)
        {
            GetNode().Fail(message);
            Logger.Error(message);
        }

        public static void LogFail(Exception ex, string message)
        {
            GetNode().Fail($"{message}: {ex.Message}");
            if (!string.IsNullOrEmpty(ex.StackTrace))
            {
                GetNode().Fail($"<pre>{ex.StackTrace}</pre>");
            }
            Logger.Error(ex, message);
        }

        public static void LogWarning(string message)
        {
            GetNode().Warning(message);
            Logger.Warning(message);
        }

        public static void LogSkip(string message)
        {
            GetNode().Skip(message);
            Logger.Warning($"⊘ {message}");
        }

        public static void AttachScreenshot(string screenshotPath, string title = "Screenshot")
        {
            if (System.IO.File.Exists(screenshotPath))
            {
                // Convert to relative path for HTML report
                // Screenshots are in TestReports/Screenshots/, report is in TestReports/
                var fileName = System.IO.Path.GetFileName(screenshotPath);
                var relativePath = $"Screenshots/{fileName}";
                
                GetNode().AddScreenCaptureFromPath(relativePath, title);
                Logger.Info($"Screenshot attached: {title} (Path: {relativePath})");
            }
            else
            {
                Logger.Warning($"Screenshot file not found: {screenshotPath}");
            }
        }

        public static void RemoveTest()
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            _testMap.TryRemove(threadId, out _);
            _nodeMap.TryRemove(threadId, out _);
        }
    }
}
