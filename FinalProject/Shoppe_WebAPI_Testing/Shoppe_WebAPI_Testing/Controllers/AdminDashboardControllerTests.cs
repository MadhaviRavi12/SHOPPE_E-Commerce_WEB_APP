using NUnit.Framework;
using Shoppe_WebAPI_Server.Controllers.Admin;

namespace Shoppe_WebAPI_Testing.Controllers
{
    [TestFixture]
    public class AdminDashboardControllerTests
    {
        [Test]
        public void AdminDashboardController_Class_ShouldExist()
        {
            var type = typeof(AdminDashboardController);

            Assert.That(type, Is.Not.Null);
        }

        [Test]
        public void AdminDashboardController_ShouldHaveGetStatsMethod()
        {
            var method = typeof(AdminDashboardController).GetMethod("GetStats");

            Assert.That(method, Is.Not.Null);
        }
    }
}
