using NUnit.Framework;
using Shoppe_WebAPI_Server.Controllers;

namespace Shoppe_WebAPI_Testing.Controllers
{
    [TestFixture]
    public class AccountControllerTests
    {
        [Test]
        public void AccountController_Class_ShouldExist()
        {
            var type = typeof(AccountController);

            Assert.That(type, Is.Not.Null);
        }

        [Test]
        public void AccountController_ShouldHaveLoginMethod()
        {
            var method = typeof(AccountController).GetMethod("Login");

            Assert.That(method, Is.Not.Null);
        }
    }
}
