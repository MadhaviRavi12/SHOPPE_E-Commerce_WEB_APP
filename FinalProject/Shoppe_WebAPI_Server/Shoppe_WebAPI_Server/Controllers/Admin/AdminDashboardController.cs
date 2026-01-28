using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers.Admin
{
    [RoutePrefix("api/admin/dashboard")]
    public class AdminDashboardController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpGet]
        [Route("stats")]
        public IHttpActionResult GetStats()
        {
            return Ok(new
            {
                TotalCustomers = db.Customers.Count(),
                TotalRetailers = db.Retailers.Count(),
                PendingRetailers = db.Retailers.Count(r => !r.IsApproved),
                PendingProducts = db.Products.Count(p => !p.IsApproved),
                TotalOrders = db.Orders.Count()
            });
        }
    }
}
