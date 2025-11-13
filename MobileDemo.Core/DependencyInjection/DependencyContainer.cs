using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using MobileDemo.Core.Utils;
using MobileDemo.Core.Configurations;
using MobileDemo.Core.Steps;

namespace MobileDemo.Core.DependencyInjection
{
    public static class DependencyContainer
    {
        private static bool _isInitialized;
        private static IServiceProvider _serviceProvider;
        private static ServiceCollection _services;
        private static readonly object _lock = new object();
        
        /// <summary>
        /// Gets the service provider instance.
        /// </summary>
        public static IServiceProvider ServiceProvider => _serviceProvider ?? 
            throw new InvalidOperationException("DependencyContainer has not been initialized. Call Initialize() first.");
            
        public static void Initialize()
        {
            lock (_lock)
            {
                if (_isInitialized) return;
                
                _services = new ServiceCollection();
                
                // Register core services
                _services.AddLogging(configure => 
                    configure.AddConsole()
                    .SetMinimumLevel(global::Microsoft.Extensions.Logging.LogLevel.Information));
                
                // Register configuration
                var config = AppConfigLoader.Load();
                _services.AddSingleton(config);
                _services.AddSingleton<AppiumServerManager>();
                
                _isInitialized = true;
            }
        }

        /// <summary>
        /// Register a transient service
        /// </summary>
        public static void RegisterTransient<TService, TImplementation>()
            where TImplementation : class, TService
            where TService : class
        {
            lock (_lock)
            {
                EnsureInitialized();
                _services.AddTransient<TService, TImplementation>();
                RebuildServiceProvider();
            }
        }
        
        /// <summary>
        /// Register a singleton service
        /// </summary>
        public static void RegisterSingleton<TService, TImplementation>()
            where TImplementation : class, TService
            where TService : class
        {
            lock (_lock)
            {
                EnsureInitialized();
                _services.AddSingleton<TService, TImplementation>();
                RebuildServiceProvider();
            }
        }
        
        /// <summary>
        /// Register a transient service with factory
        /// </summary>
        public static void RegisterTransient<TService>(Func<IServiceProvider, TService> factory) where TService : class
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            
            lock (_lock)
            {
                EnsureInitialized();
                _services.AddTransient<TService>(factory);
                RebuildServiceProvider();
            }
        }

        /// <summary>
        /// Register a singleton with factory
        /// </summary>
        public static void RegisterSingleton<TService>(Func<TService> factory) where TService : class
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            
            lock (_lock)
            {
                EnsureInitialized();
                _services.AddSingleton<TService>(sp => factory());
                RebuildServiceProvider();
            }
        }
        
        
        private static void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                throw new InvalidOperationException("DependencyContainer must be initialized before registering services. Call Initialize() first.");
            }
        }
        
        private static void RebuildServiceProvider()
        {
            _serviceProvider = _services.BuildServiceProvider();
        }

        /// <summary>
        /// Resolve a service from the container
        /// </summary>
        public static T Resolve<T>() where T : class
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("ServiceProvider not built. Ensure services are registered and Initialize() was called.");
            }
            
            var service = _serviceProvider.GetService<T>();
            if (service == null)
            {
                throw new InvalidOperationException($"No registration found for type {typeof(T).Name}");
            }
            
            return service;
        }

        /// <summary>
        /// Reset the container (useful for testing)
        /// </summary>
        public static void Reset()
        {
            lock (_lock)
            {
                if (_serviceProvider is IDisposable disposable)
                {
                    try
                    {
                        disposable.Dispose();
                    }
                    catch (Exception ex)
                    {
                        TestContext.WriteLine($"Error disposing service provider: {ex.Message}");
                    }
                }
                
                _serviceProvider = null;
                _services = null;
                _isInitialized = false;
            }
        }
    }
}
