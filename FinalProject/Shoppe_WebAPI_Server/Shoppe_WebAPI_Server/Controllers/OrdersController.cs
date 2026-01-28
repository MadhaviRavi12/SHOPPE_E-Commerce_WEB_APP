using Antlr.Runtime.Tree;
using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers
{
    [Authorize(Roles ="3")]
    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        //routing -> POST /api/orders/place?customerId=1001
        [HttpPost]
        [Route("place/{customerId}")]
        public IHttpActionResult PlaceOrder(int customerId)
        {
            var cartItems = db.Carts
                .Where(c => c.CustomerId == customerId)
                .ToList();

            if(!cartItems.Any())
            {
                return BadRequest("Cart is empty");
            }

            decimal totalAmount = 0;
            foreach (var item in cartItems)
            {
                if(item.Product.Quantity<item.Quantity)
                {
                    return BadRequest($"Insufficient stock for {item.Product.ProductName}");
                }
                totalAmount += item.Quantity * item.Product.Price;
            }

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = "Placed"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            foreach(var item in cartItems)
            {
                db.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
                item.Product.Quantity -= item.Quantity;
                if(item.Product.Quantity==0)
                {
                    item.Product.IsOutOfStock = true;
                }
            }

            db.OrderTrackings.Add(new OrderTracking
            {
                OrderId = order.OrderId,
                OrderStatus = "Placed",
                Remarks = "Order has been placed successfully",
                StatusDate = DateTime.UtcNow
            });

            db.Carts.RemoveRange(cartItems);
            db.SaveChanges();

            return Ok(new
            {
                order.OrderId,
                order.TotalAmount,
                order.OrderStatus
            });
        }

        //routing -> GET /api/orders/track/10
        [HttpGet]
        [Route("track/{orderId}")]
        public IHttpActionResult TrackOrder(int orderId)
        {
            var tracking = db.OrderTrackings
                .Where(t => t.OrderId == orderId)
                .OrderBy(t => t.StatusDate)
                .Select(t => new
                {
                    t.OrderStatus,
                    t.StatusDate,
                    t.Remarks
                }).ToList();

            if(!tracking.Any())
            {
                return NotFound();
            }

            return Ok(tracking);
        }

        //routing -> GET /api/orders/customer/1001
        [HttpGet]
        [Route("customer/{customerId}")]
        public IHttpActionResult GetOrdersByCustomer (int customerId)
        {
            var orders = db.Orders
                .Where(o => o.CustomerId == customerId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.TotalAmount,
                    o.OrderStatus,
                    Items = o.OrderDetails.Select(i => new
                    {
                        i.Product.ProductName,
                        i.Quantity,
                        i.Price,
                        Total=i.Quantity*i.Price
                    })
                }).OrderByDescending(o => o.OrderDate).ToList();

            return Ok(orders);
        }
    }
}
