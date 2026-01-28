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
    [RoutePrefix("api/admin/products")]
    public class AdminProductsController : ApiController
    {
        private readonly ShoppeDBEntities7 db=new ShoppeDBEntities7();


        //routing -> Get ->  /api/admin/products/pending
        //Authorization: Bearer <ADMIN_JWT>
        [HttpGet]
        [Route("pending")]
        
        public IHttpActionResult GetPendingProducts()
        {
            var products = db.Products
                .Where(p => p.IsApproved == false)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.Quantity,
                    p.CreatedDate,
                    CategoryName=p.Category.CategoryName,
                    Retailer = p.Retailer.BusinessName
                }).ToList();

            return Ok(products);
        }

        //routing -> Put ->  /api/admin/products/approve?productId=1&approve=true
        //Authorization: Bearer<ADMIN_JWT>


        [HttpPut]
        [Route("approve")]
        public IHttpActionResult ApproveProduct(int productId,bool approve)
        {
            db.sp_Product_Approve(productId, approve);
            return Ok("Product approval updated");
        }
    }
}
