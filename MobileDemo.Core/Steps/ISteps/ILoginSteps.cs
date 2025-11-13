using MobileDemo.Core.Attributes;

namespace MobileDemo.Core.Steps.ISteps
{
    public interface ILoginSteps
    {
        [Step("Login to the application")]
        void Login(string username, string password);
    }
}
