using System;

namespace MobileDemo.Core.Configurations
{
    public class AppConfig
    {
        public string PlatformName { get; set; }
        public string PlatformVersion { get; set; }
        public string DeviceName { get; set; }
        public string AppPackage { get; set; }
        public string AppActivity { get; set; }
        public string AppiumServerUrl { get; set; }
        public int ImplicitWaitTimeout { get; set; } = 10;
        public int DefaultWaitTimeout { get; set; } = 30;
        public string BundleId { get; set; }
        public string AppPath { get; set; }
    }
}
