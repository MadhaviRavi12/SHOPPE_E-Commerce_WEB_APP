using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.Models;
using Shoppe_WebAPI_Server.DTOs;

namespace Shoppe_WebAPI_Server.Controllers.Retailer
{
    [Authorize(Roles ="2")]
    [RoutePrefix("api/retailer/dashboard")]
    public class RetailerDashboardController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpGet]
        [Route("profile/{accountId}")]
        public IHttpActionResult GetProfile(int accountId)
        {
            var retailer = db.Retailers
                .Where(r => r.AccountId == accountId)
                .Select(r => new
                {
                    r.RetailerId,
                    r.RetailerName,
                    r.BusinessName,
                    r.IsApproved,
                    r.Account.Email,
                    r.Account.Mobile
                }).FirstOrDefault();

            return Ok(retailer);
        }

        [HttpGet]
        [Route("products/{retailerId}")]
        public IHttpActionResult GetMyProducts(int retailerId)
        {
            var products = db.Products
                .Where(p => p.RetailerId == retailerId)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.Quantity,
                    p.IsApproved
                }).ToList();

            return Ok(products);
        }
    }
}
