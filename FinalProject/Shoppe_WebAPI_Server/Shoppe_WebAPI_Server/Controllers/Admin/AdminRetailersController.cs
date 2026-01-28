using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers.Admin
{
    [Authorize(Roles ="1")]
    [RoutePrefix("api/admin/retailers")]
    public class AdminRetailersController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        //routing -> GET /api/admin/retailers/pending
        [HttpGet]
        [Route("pending")]
        public IHttpActionResult GetPendingRetailers()
        {
            var retailers = db.Retailers
                .Where(r => r.IsApproved == false)
                .Select(r =>
                new
                {
                    r.RetailerId,
                    r.RetailerName,
                    r.BusinessName,
                    r.ApprovedDate
                }).ToList();

            return Ok(retailers);
        }

        //routing ->/api/admin/retailers/approve/101
        ////Authorization: Bearer<ADMIN_JWT>
        [HttpPut]
        [Route("approve/{retailerId}")]
        public IHttpActionResult ApproveRetailer(int retailerId)
        {
            var retailer = db.Retailers.Find(retailerId);
            if(retailer==null)
            {
                return NotFound();
            }

            retailer.IsApproved = true;
            retailer.ApprovedDate = DateTime.UtcNow;

            db.SaveChanges();

            return Ok("Retailer approved successfully");

        }


    }
}
