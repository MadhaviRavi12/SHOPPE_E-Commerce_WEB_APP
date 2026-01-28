using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Management;

namespace Shoppe_WebAPI_Server.Controllers.Customer
{
    [Authorize(Roles = "3")]
    [RoutePrefix("api/customer")]
    public class CustomerFeaturesController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        //adding the product to wishlist
        //routing -> POST   /api/customer/wishlist/add?customerId=1001&productId=5
        [HttpPost]
        [Route("wishlist/add")]
        public IHttpActionResult AddToWishlist(int customerId, int productId)
        {
            var product = db.Products
                .FirstOrDefault(p => p.ProductId == productId && p.IsApproved);

            if (product == null)
                return BadRequest("Product not available");

            bool exists =db.Wishlists
                .Any(w=>w.CustomerId==customerId && w.ProductId==productId);

            if (exists)
                return BadRequest("product already in wishlist");

            db.Wishlists.Add(
                new Wishlist
                {
                    CustomerId = customerId,
                    ProductId = productId
                });

            db.SaveChanges();
            return Ok("Added to Wishlist");
        }

        //viewing the wishlist
        //routing -> GET    /api/customer/wishlist/1001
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
                    w.Product.ImageUrl,
                    w.Product.IsOutOfStock,
                    CategoryName = w.Product.Category.CategoryName,
                    RetailerName = w.Product.Retailer.RetailerName
                }).ToList();

            return Ok(wishlist);
        }

        //routing -> DELETE /api/customer/wishlist/remove?customerId=1001&productId=5
        //delete from wishlist
        [HttpDelete]
        [Route("wishlist/remove")]
        public IHttpActionResult RemoveWishlist(int customerId, int productId)
        {
            var item = db.Wishlists
                .FirstOrDefault(w => w.CustomerId == customerId && w.ProductId == productId);

            if (item == null)
                return NotFound();

            db.Wishlists.Remove(item);
            db.SaveChanges();
            return Ok("Removed from Wishlist");

        }

        //adding the product to cart
        //routing -> POST   /api/customer/cart/add?customerId=1001&productId=5&quantity=2
        [HttpPost]
        [Route("cart/add")]
        public IHttpActionResult AddToCart(int customerId, int productId,int quantity)
        {
            if (quantity <= 0)
                return BadRequest("Invalid Quantity");

            var product = db.Products
                .FirstOrDefault(p => p.ProductId == productId && p.IsApproved);

            if (product == null)
                return BadRequest("Product not available");

            var cartItem = db.Carts
                .FirstOrDefault(c => c.CustomerId == customerId && c.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                db.Carts.Add(new Cart
                {
                    CustomerId = customerId,
                    ProductId = productId,
                    Quantity = quantity

                });

            }

            db.SaveChanges();
            return Ok("Added to Cart");

        }

        //viewing the cart
        //routing -> GET    /api/customer/cart/1001
        [HttpGet]
        [Route("cart/{customerId}")]
        public IHttpActionResult GetCart(int customerId)
        {
            var cart = db.Carts
                .Where(c => c.CustomerId == customerId).
                Select(c => new
                {
                    c.Product.ProductId,
                    c.Product.ProductName,
                    c.Quantity,
                    c.Product.Price,
                    Total = c.Quantity * c.Product.Price
                }).ToList();
            return Ok(cart);
        }

        //updating cart quantity
        //routing -> PUT    /api/customer/cart/update?customerId=1001&productId=5&quantity=3
        [HttpPut]
        [Route("cart/update")]
        public IHttpActionResult UpdateCart(int customerId, int productId,int quantity)
        {
            var cartItem =db.Carts
                .FirstOrDefault(c=>c.CustomerId==customerId && c.ProductId==productId);

            if (cartItem == null)
                return NotFound();

            if (quantity <= 0) db.Carts.Remove(cartItem);

            else
                cartItem.Quantity = quantity;

            db.SaveChanges();
            return Ok("Cart Updated");
        }

        //removing the product from the cart
        //routing -> DELETE /api/customer/cart/remove?customerId=1001&productId=5
        [HttpDelete]
        [Route("cart/remove")]
        public IHttpActionResult RemoveFromCart(int customerId, int productId)
        {
            var cartItem = db.Carts
                .FirstOrDefault(c => c.CustomerId == customerId && c.ProductId == productId);

            if (cartItem == null)
            {
                return NotFound();

            }

            db.Carts.Remove(cartItem);
            db.SaveChanges();
            return Ok("Removed from cart");
        }
       
    }
}
