using System;

namespace MobileDemo.Core.Attributes
{
    /// <summary>
    /// Attribute to mark and document test steps with automatic logging
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class StepAttribute : Attribute
    {
        public string Description { get; }
        public bool LogArguments { get; set; } = true;

        public StepAttribute(string description)
        {
            Description = description;
        }
    }
}
