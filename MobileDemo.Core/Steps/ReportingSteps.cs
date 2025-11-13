using MobileDemo.Core.Reporting;

namespace MobileDemo.Core.Steps
{
    /// <summary>
    /// Base class for steps with reporting capabilities
    /// </summary>
    public abstract class ReportingSteps
    {
        protected void LogStep(string stepDescription)
        {
            ExtentTestManager.LogInfo($"📝 {stepDescription}");
        }

        protected void LogAction(string action)
        {
            ExtentTestManager.LogInfo($"▶ {action}");
        }

        protected void LogVerification(string verification)
        {
            ExtentTestManager.LogPass($"✓ {verification}");
        }

        protected void LogWarning(string warning)
        {
            ExtentTestManager.LogWarning($"⚠ {warning}");
        }

        protected void LogError(string error)
        {
            ExtentTestManager.LogFail($"✗ {error}");
        }
    }
}
