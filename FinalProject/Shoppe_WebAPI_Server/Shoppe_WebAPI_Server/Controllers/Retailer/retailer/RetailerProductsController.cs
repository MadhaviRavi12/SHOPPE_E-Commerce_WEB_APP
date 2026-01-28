using Shoppe_WebAPI_Server.DTOs;
using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers.Retailer
{
    [Authorize(Roles = "2")]
    [RoutePrefix("api/retailer/products")]
    public class RetailerProductsController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        //routing -> POST /api/retailer/products/add
        [HttpPost]
        [Route("add")]
        public IHttpActionResult AddProduct(ProductAddRequest request)
        {
            if (request == null)
                return BadRequest("Request body is missing or invalid JSON");

            if (!ModelState.IsValid) 
                
                return BadRequest("Invalid Product data"); 
            
            try
            {
                int productId = db.Database.SqlQuery<int>(
                    "EXEC sp_Product_Add @ProductName, @Description, @Price, @Quantity, @CategoryId, @RetailerId, @ImageUrl",
                    new SqlParameter("@ProductName", request.ProductName),
                    new SqlParameter("@Description", request.Description),
                    new SqlParameter("@Price", request.Price),
                    new SqlParameter("@Quantity", request.Quantity),
                    new SqlParameter("@CategoryId", request.CategoryId),
                    new SqlParameter("@RetailerId", request.RetailerId),
                    new SqlParameter("@ImageUrl", (object)request.ImageUrl ?? DBNull.Value)
                ).FirstOrDefault();

                return Ok(new
                {
                    Message = "Product submitted successfully and waiting for admin approval",
                    ProductId = productId
                });
            } 
            catch 
            { 
                return BadRequest("Retailer not approved or invalid data"); 
            }
          

        }

        //routing -> GET /api/retailer/products/my/101

        [HttpGet]
        [Route("my/{retailerId}")]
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
                    p.IsApproved,
                    p.IsOutOfStock
                }).ToList();

            return Ok(products);
        }

        //routing -> PUT /api/retailer/products/stock/update?productId=100&quantity=50
        [HttpPut]
        [Route("stock/update")]
        public IHttpActionResult UpdateStock(int productId, int quantity)
        {
            if (quantity < 0)
                return BadRequest("Quantity cannot be negative");

            var product = db.Products.Find(productId);

            if (product == null)
                return NotFound();

            product.Quantity = quantity;
            db.SaveChanges();

            return Ok("Stock updated successfully");
        }

        //routing -> DELETE /api/retailer/products/delete/100
        [HttpDelete]
        [Route("delete/{productId}")]
        public IHttpActionResult DeleteProduct(int productId)
        {
            var product = db.Products.Find(productId);
            if(product==null)
            {
                return NotFound();
            }
            if(product.IsApproved)
            {
                 return BadRequest("Approved products cannot be deleted");
            }

            db.Products.Remove(product);
            db.SaveChanges();
            return Ok("Product deleted successfully");
        }

    }
}
