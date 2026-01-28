using NUnit.Framework;
using Shoppe_WebAPI_Server.Controllers;

namespace Shoppe_WebAPI_Testing.Controllers
{
    [TestFixture]
    public class OrdersControllerTests
    {
        [Test]
        public void OrdersController_Class_ShouldExist()
        {
            var type = typeof(OrdersController);

            Assert.That(type, Is.Not.Null);
        }

        [Test]
        public void OrdersController_ShouldHavePlaceOrderMethod()
        {
            var method = typeof(OrdersController).GetMethod("PlaceOrder");

            Assert.That(method, Is.Not.Null);
        }
    }
}
