using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.Models;
using Shoppe_WebAPI_Server.DTOs;
using System.IdentityModel.Tokens;
using Antlr.Runtime.Tree;

namespace Shoppe_WebAPI_Server.Controllers.Customer
{
    [Authorize(Roles ="3")]
    [RoutePrefix("api/customer/compare")]
    public class CompareController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();


        [HttpPost]
        [Route("add")]
        public IHttpActionResult AddCompare(int customerId, int productId)
        {
            try
            {
                db.sp_AddToCompare(customerId, productId);
                return Ok("Product added tp compare list");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("remove")]
        public IHttpActionResult RemoveFromCompare(int customerId, int productId)
        {
            db.sp_RemoveFromCompare(customerId, productId);
            return Ok("product removed from compare list");

        }

        [HttpGet]
        [Route("{customerId}")]
        public IHttpActionResult GetCompareProducts(int customerId)
        {
            var spRows = db.sp_GetCompareProducts(customerId).ToList();
            var spIds=spRows.Select(r=>r.ProductId).ToList();

            var efproducts = db.Products
                .Where(p=>spIds.Contains(p.ProductId))
                .Select(p => new 
                {
                    p.ProductId,
                    p.IsOutOfStock,
                    CategoryName=p.Category.CategoryName,
                    RetailerName =p.Retailer.RetailerName
                }).ToList();

            var enriched = (from s in spRows
                            join e in efproducts on s.ProductId equals e.ProductId
                            select new CompareProductDto
                            {
                                ProductId = s.ProductId,
                                ProductName = s.ProductName,
                                Price = s.Price,
                                ImageUrl = s.ImageUrl,
                                CategoryName = e.CategoryName,
                                RetailerName = e.RetailerName,
                                IsOutOfStock = Convert.ToBoolean(e.IsOutOfStock)
                            }).ToList();

            return Ok(enriched);
        }
    }
}
