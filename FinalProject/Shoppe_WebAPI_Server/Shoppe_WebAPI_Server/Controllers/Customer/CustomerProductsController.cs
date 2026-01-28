
using Shoppe_WebAPI_Server.DTOs;
using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Shoppe_WebAPI_Server.Controllers.Customer
{
    [RoutePrefix("api/customer/products")]
    public class CustomerProductsController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();


        //routing -> /api/customer/products/home
        [HttpGet]
        [Route("home")]
        public IHttpActionResult GetHomeProducts()
        {
            try
            {
                var prods = db.Products
                 .Where(p => p.IsApproved)
                 .OrderByDescending(p => p.CreatedDate)
                 .Take(20)
                 .Select(p => new
                 {
                     p.ProductId,
                     p.ProductName,
                     p.Price,
                     p.ImageUrl,
                     p.IsOutOfStock,
                     CategoryName = p.Category.CategoryName
                 }).ToList();

                return Ok(prods);
            }
            catch(Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        // GET /api/customer/products/{id}
        [HttpGet]
        [Route("{id:int}")]
        [AllowAnonymous] // keep or remove based on your auth plan
        public IHttpActionResult GetById(int id)
        {
            if (id <= 0) return BadRequest("Invalid product id.");

            try
            {
                var dto = db.Products
                    .Where(x => x.ProductId == id && x.IsApproved)
                    .Select(x => new HomeProductDto
                    {
                        ProductId = x.ProductId,
                        ProductName = x.ProductName,
                        Price = x.Price,
                        ImageUrl = x.ImageUrl,
                        // If IsOutOfStock is bool? in DB, use coalesce; remove Convert.ToBoolean
                        IsOutOfStock = (x.IsOutOfStock ?? false),
                        // Category might be optional; EF will left-join. Null-safe projection:
                        CategoryName = x.Category != null ? x.Category.CategoryName : null
                    })
                    .FirstOrDefault();

                if (dto == null) return NotFound();
                return Ok(dto);
            }
            catch (Exception ex)
            {
                // Optional: add logging here
                return InternalServerError(ex);
            }
        }



        //routing -> /api/customer/products/search?q=iphone
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search([FromUri]string q)
        {
            if(string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Text is required");
            }
            try
            {
                var prods = db.Products
                  .Where(p => p.IsApproved &&
                              (p.ProductName.Contains(q) || p.Description.Contains(q)))
                  .Select(p => new
                  {
                      p.ProductId,
                      p.ProductName,
                      p.Price,
                      p.ImageUrl,
                      p.IsOutOfStock,
                      CategoryName = p.Category.CategoryName
                  }).ToList();

                return Ok(prods);
            }
            catch(Exception ex)
            {
                return InternalServerError(ex);
            }
        }




    }
}
