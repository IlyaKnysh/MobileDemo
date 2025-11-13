using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using OpenQA.Selenium;
using System.Linq;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace MobileDemo.Core
{
    public static class DependencyContainer
    {
        private static IServiceProvider _serviceProvider;
        private static IServiceCollection _services;
        private static readonly object _lock = new object();
        private static bool _isInitialized;

        /// <summary>
        /// Gets the service provider instance.
        /// </summary>
        public static IServiceProvider ServiceProvider 
        { 
            get 
            {
                if (!_isInitialized)
                {
                    throw new InvalidOperationException("DependencyContainer has not been initialized. Call Initialize() first.");
                }
                return _serviceProvider; 
            }
        }

        /// <summary>
        /// Initializes the dependency container with the specified services.
        /// </summary>
        /// <param name="services">Optional service collection to use.</param>
        public static void Initialize(IServiceCollection services = null)
        {
            if (_isInitialized) return;

            lock (_lock)
            {
                if (_isInitialized) return;

                _services = services ?? new ServiceCollection();
                
                // Add logging if not already added
                if (!_services.Any(s => s.ServiceType == typeof(ILoggerFactory)))
                {
                    _services.AddLogging(configure => 
                        configure.AddConsole()
                        .SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information));
                }

                _serviceProvider = _services.BuildServiceProvider();
                _isInitialized = true;
                
                TestContext.WriteLine($"DependencyContainer initialized with {_services.Count} services");
            }
        }

        public static void Register<TService, TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where TImplementation : class, TService
            where TService : class
        {
            if (_services == null)
            {
                _services = new ServiceCollection();
            }

            var descriptor = new ServiceDescriptor(
                typeof(TService),
                typeof(TImplementation),
                lifetime);

            // Remove existing registration if it exists
            var existingDescriptor = _services.FirstOrDefault(
                s => s.ServiceType == typeof(TService));

            if (existingDescriptor != null)
            {
                _services.Remove(existingDescriptor);
            }

            _services.Add(descriptor);
            _serviceProvider = _services.BuildServiceProvider();
        }

        public static T Resolve<T>() where T : class
        {
            if (_serviceProvider == null)
            {
                throw new InvalidOperationException("DependencyContainer has not been initialized. Call Initialize() first.");
            }

            try
            {
                return _serviceProvider.GetRequiredService<T>();
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(
                    $"Failed to resolve service of type {typeof(T).Name}. " +
                    "Make sure it's registered in the container.", ex);
            }
        }
    }
}
