using Microsoft.Extensions.Logging;

namespace MobileDemo.Core.Utils
{
    /// <summary>
    /// Provides retry logic for flaky test operations
    /// </summary>
    public static class RetryHelper
    {
        /// <summary>
        /// Retry an action with exponential backoff
        /// </summary>
        public static void RetryOnException<TException>(
            Action action, 
            int maxAttempts = 3, 
            int delayMs = 1000,
            ILogger logger = null) where TException : Exception
        {
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch (TException ex)
                {
                    if (attempt == maxAttempts)
                    {
                        logger?.LogError(ex, $"Failed after {maxAttempts} attempts");
                        throw;
                    }

                    var delay = delayMs * attempt; // Linear backoff
                    logger?.LogWarning($"Attempt {attempt} failed: {ex.Message}. Retrying in {delay}ms...");
                    Thread.Sleep(delay);
                }
            }
        }

        /// <summary>
        /// Retry a function with exponential backoff
        /// </summary>
        public static T RetryOnException<T, TException>(
            Func<T> func, 
            int maxAttempts = 3, 
            int delayMs = 1000,
            ILogger logger = null) where TException : Exception
        {
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    return func();
                }
                catch (TException ex)
                {
                    if (attempt == maxAttempts)
                    {
                        logger?.LogError(ex, $"Failed after {maxAttempts} attempts");
                        throw;
                    }

                    var delay = delayMs * attempt;
                    logger?.LogWarning($"Attempt {attempt} failed: {ex.Message}. Retrying in {delay}ms...");
                    Thread.Sleep(delay);
                }
            }

            throw new InvalidOperationException("Retry logic failed unexpectedly");
        }

        /// <summary>
        /// Retry async operation with exponential backoff
        /// </summary>
        public static async Task<T> RetryOnExceptionAsync<T, TException>(
            Func<Task<T>> func,
            int maxAttempts = 3,
            int delayMs = 1000,
            ILogger logger = null) where TException : Exception
        {
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    return await func();
                }
                catch (TException ex)
                {
                    if (attempt == maxAttempts)
                    {
                        logger?.LogError(ex, $"Failed after {maxAttempts} attempts");
                        throw;
                    }

                    var delay = delayMs * attempt;
                    logger?.LogWarning($"Attempt {attempt} failed: {ex.Message}. Retrying in {delay}ms...");
                    await Task.Delay(delay);
                }
            }

            throw new InvalidOperationException("Retry logic failed unexpectedly");
        }
    }
}
