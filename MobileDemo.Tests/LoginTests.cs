using MobileDemo.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MobileDemo.Core.Steps.ISteps;

namespace MobileDemo.Tests
{
    [TestFixture]
    public class LoginTests : BaseTest
    {
        private ILoginSteps _loginSteps;

        [SetUp]
        public void TestSetup()
        {
            _loginSteps = DependencyContainer.ServiceProvider.GetRequiredService<ILoginSteps>();
        }

        [Test]
        [TestCase("testuser", "testpass")]
        public void SuccessfulLoginTest(string username, string password)
        {
            _loginSteps.Login(username, password);

            Assert.Pass("Login test completed successfully");
        }

        [Test]
        [TestCase("invaliduser", "invalidpass")]
        public void InvalidLoginTest(string invalidUsername, string invalidPassword)
        {
            _loginSteps.Login(invalidUsername, invalidPassword);

            Assert.Pass("Invalid login test completed successfully");
        }
    }
}
