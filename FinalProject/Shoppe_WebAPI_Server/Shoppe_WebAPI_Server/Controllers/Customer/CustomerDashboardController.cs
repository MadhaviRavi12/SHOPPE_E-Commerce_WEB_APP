using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.Models;
using Shoppe_WebAPI_Server.DTOs;


namespace Shoppe_WebAPI_Server.Controllers.Customer
{
    [Authorize(Roles ="3")]
    [RoutePrefix("api/customer/dashboard")]
    public class CustomerDashboardController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpGet]
        [Route("profile/{accountId}")]
        public IHttpActionResult GetProfile(int accountId)
        {
            var cust = db.Customers
                .Where(c => c.AccountId == accountId)
                .Select(c => new
                {
                    c.CustomerId,
                    c.CustomerName,
                    c.Account.Email,
                    c.Account.Mobile,
                    c.Account.Address
                }).FirstOrDefault();

            return Ok(cust);
        }

        [HttpGet]
        [Route("orders/{customerId}")]
        public IHttpActionResult GetOrders(int customerId)
        {
            var orders = db.Orders.Where
                (o => o.CustomerId == customerId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatus
                }).ToList();

            return Ok(orders);
        }

        [HttpGet]
        [Route("wishlist/{customerId}")]
        public IHttpActionResult GetWishlist(int customerId)
        {
            var wishlist = db.Wishlists
                .Where(w => w.CustomerId == customerId)
                .Select(w => new
                {
                    w.Product.ProductId,
                    w.Product.ProductName,
                    w.Product.Price,
                    w.Product.ImageUrl
                }).ToList();

            return Ok(wishlist);
        }

        [HttpGet]
        [Route("compare/{customerId}")]
        public IHttpActionResult GetCompareProducts(int customerId)
        {
            var products = db.sp_GetCompareProducts(customerId).ToList();

            return Ok(products);
        }
    }
}
