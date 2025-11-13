using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MobileDemo.Core.Configurations
{
    public static class AppConfigLoader
    {
        public static AppConfig Load()
        {
            // Try to find appsettings.json in the application base directory
            var basePath = AppContext.BaseDirectory;
            var configPath = Path.Combine(basePath, "appsettings.json");

            // If not found in the base directory, try the current directory
            if (!File.Exists(configPath))
            {
                configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            }

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException(
                    $"Could not find appsettings.json. Tried paths:\n{Path.Combine(basePath, "appsettings.json")}\n{Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")}");
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.GetDirectoryName(configPath))
                .AddJsonFile(Path.GetFileName(configPath), optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();
            services.Configure<AppConfig>(configuration.GetSection("AppConfig"));
            
            var serviceProvider = services.BuildServiceProvider();
            var config = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<AppConfig>>().Value;
            
            // Ensure URLs are properly formatted
            if (!string.IsNullOrEmpty(config.AppiumServerUrl) && 
                Uri.TryCreate(config.AppiumServerUrl, UriKind.Absolute, out var serverUrl))
            {
                config.AppiumServerUrl = serverUrl.ToString();
            }
            
            return config;
        }
    }
}
