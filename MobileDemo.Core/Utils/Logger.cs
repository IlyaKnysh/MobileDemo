using System;

namespace MobileDemo.Core.Utils
{
    /// <summary>
    /// Simple console logger for test automation
    /// </summary>
    public static class Logger
    {
        public static void Info(string message)
        {
            Log("INFO", message);
        }

        public static void Debug(string message)
        {
            Log("DEBUG", message);
        }

        public static void Warning(string message)
        {
            Log("WARN", message);
        }

        public static void Error(string message)
        {
            Log("ERROR", message);
        }

        public static void Error(Exception ex, string message)
        {
            Log("ERROR", $"{message}: {ex.Message}");
            if (ex.StackTrace != null)
            {
                Console.WriteLine(ex.StackTrace);
            }
        }

        private static void Log(string level, string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            Console.WriteLine($"[{timestamp}] [{level}] {message}");
        }
    }
}
