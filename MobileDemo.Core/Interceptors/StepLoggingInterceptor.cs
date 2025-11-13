using System;
using System.Linq;
using System.Reflection;
using MobileDemo.Core.Attributes;
using MobileDemo.Core.Reporting;
using MobileDemo.Core.Utils;

namespace MobileDemo.Core.Interceptors
{
    /// <summary>
    /// Proxy class that intercepts method calls and logs steps automatically
    /// </summary>
    /// <typeparam name="T">The interface type to proxy</typeparam>
    public class StepLoggingInterceptor<T> : DispatchProxy where T : class
    {
        private T _target;

        public static T Create(T target)
        {
            var proxy = Create<T, StepLoggingInterceptor<T>>() as StepLoggingInterceptor<T>;
            proxy._target = target;
            return proxy as T;
        }

        protected override object Invoke(MethodInfo targetMethod, object[] args)
        {
            Logger.Debug($"Interceptor invoked for method: {targetMethod.Name}");
            
            var stepAttribute = targetMethod.GetCustomAttribute<StepAttribute>();

            if (stepAttribute != null)
            {
                Logger.Debug($"Step attribute found: {stepAttribute.Description}");
                LogStepExecution(stepAttribute, targetMethod, args);
            }
            else
            {
                Logger.Debug($"No Step attribute found on method: {targetMethod.Name}");
            }

            try
            {
                var result = targetMethod.Invoke(_target, args);

                if (stepAttribute != null)
                {
                    ExtentTestManager.LogPass($"✓ Step completed: {stepAttribute.Description}");
                }

                return result;
            }
            catch (Exception ex)
            {
                if (stepAttribute != null)
                {
                    var actualException = ex.InnerException ?? ex;
                    ExtentTestManager.LogFail(actualException, $"✗ Step failed: {stepAttribute.Description}");
                }
                throw;
            }
        }

        private void LogStepExecution(StepAttribute stepAttribute, MethodInfo method, object[] args)
        {
            var description = stepAttribute.Description;

            // Log step description
            ExtentTestManager.LogInfo($"📝 {description}");
            Logger.Info($"Step: {description}");

            // Log arguments if enabled
            if (stepAttribute.LogArguments && args != null && args.Length > 0)
            {
                var parameters = method.GetParameters();
                for (int i = 0; i < args.Length; i++)
                {
                    if (i < parameters.Length)
                    {
                        var paramName = parameters[i].Name;
                        var paramValue = FormatArgumentValue(paramName, args[i]);
                        
                        ExtentTestManager.LogInfo($"  ▸ {paramName}: {paramValue}");
                        Logger.Debug($"  Parameter {paramName}: {paramValue}");
                    }
                }
            }
        }

        private string FormatArgumentValue(string paramName, object value)
        {
            if (value == null)
            {
                return "null";
            }

            // Mask sensitive data
            var lowerParamName = paramName.ToLower();
            if (lowerParamName.Contains("password") || 
                lowerParamName.Contains("secret") || 
                lowerParamName.Contains("token") ||
                lowerParamName.Contains("key"))
            {
                return "****";
            }

            // Format based on type
            if (value is string str)
            {
                return $"\"{str}\"";
            }

            return value.ToString();
        }
    }
}
