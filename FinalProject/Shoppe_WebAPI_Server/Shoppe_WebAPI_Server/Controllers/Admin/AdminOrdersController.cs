using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers.Admin
{
    [Authorize(Roles = "1")]
    [RoutePrefix("api/admin/orders")]
    public class AdminOrdersController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        //routing-> GET /api/admin/orders
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllOrders()
        {
            var orders = db.Orders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatus,
                    CustomerEmail = o.Customer.Account.Email
                })
                .ToList();

            return Ok(orders);
        }

        //routing ->GET /api/admin/orders/5001
        [HttpGet]
        [Route("{orderId}")]
        public IHttpActionResult GetOrderDetails(int orderId )
        {
            var order = db.Orders
                .Where(o => o.OrderId == orderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatus,
                    Customer = new
                    {
                        o.Customer.CustomerId,
                        o.Customer.Account.Email,
                        o.Customer.Account.Mobile
                    },
                    Items = o.OrderDetails.Select(i => new
                    {
                        i.Product.ProductName,
                        i.Quantity,
                        i.Price,
                        Total = i.Quantity * i.Price
                    })
                }).FirstOrDefault();

            if(order==null)
            {
                return NotFound();
            }
            return Ok(order);
        }


        //routing -> PUT /api/admin/orders/status/update?orderId=5001&status=Dispatched&remarks=Courier picked up
        [HttpPut]
        [Route("status/update")]
        public IHttpActionResult UpdateOrderStatus(int orderId,string status, string remarks=null)
        {
            var order = db.Orders.Find(orderId);
            if (order == null)
            {
                return NotFound();
            }

            string[] allowedStatus =
            {
                "Approved",
                "Dispatched",
                "Delivered",
                "Cancelled"
            };

            if(!allowedStatus.Contains(status))
            {
                return BadRequest("Invalid order status");

            }

            order.OrderStatus = status;

            db.OrderTrackings.Add(new OrderTracking
            {
                OrderId = orderId,
                OrderStatus = status,
                Remarks = remarks ?? $"Order {status}",
                StatusDate = DateTime.UtcNow
            });

            db.SaveChanges();

            return Ok(new
            {
                Message = "Order Status Updated successfully",
                OrderId = orderId,
                NewStatus = status
            });
        }

    }
}
