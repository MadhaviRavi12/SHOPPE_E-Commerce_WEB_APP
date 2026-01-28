using Shoppe_MVC_Client.Approvals.Orders.Filters;
using Shoppe_MVC_Client.Models;
using Shoppe_MVC_Client.Models.Auth;
using Shoppe_MVC_Client.Services;
using Shoppe_MVC_Client.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace Shoppe_MVC_Client.Controllers
{
    [AuthorizeJwt(RolesRequired = new[] { 2 })]
    public class RetailerController : Controller
    {


        private readonly RetailerApi _api = new RetailerApi();

        public async Task<ActionResult> Dashboard()
        {
            var api = new RetailerApi();
            var accountId = (int)Session["AccountId"];
            var profile = await api.GetProfileAsync(accountId);

            var myProducts = await api.GetProductsMgmtAsync(profile.RetailerId);

            var vm = new RetailerDashboardVm
            {
                Profile = profile,
                MyProducts = myProducts ?? new List<RetailerProductDto>()
            };

            return View(vm);
        }


        public async Task<ActionResult> MyProducts()
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            var products = await _api.GetProductsMgmtAsync(profile.RetailerId);
            return View(products);
        }


        public ActionResult AddProduct() => View(new ProductAddRequest());


        [HttpPost]
        public async Task<ActionResult> AddProduct(ProductAddRequest req)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            req.RetailerId = profile.RetailerId;


            var res = await _api.AddProductAsync(req);
            if (res.IsSuccessStatusCode)
                TempData["Msg"] = "Product submitted for admin approval.";
            else
                TempData["Err"] = "Failed to submit product.";

            return RedirectToAction("MyProducts");
        }


        [HttpPost]
        public async Task<ActionResult> UpdateStock(int productId, int qty)
        {
            await _api.UpdateStockAsync(productId, qty);
            return RedirectToAction("MyProducts");
        }


        [HttpPost]
        public async Task<ActionResult> DeleteUnapproved(int productId)
        {
            await _api.DeleteUnapprovedAsync(productId);
            return RedirectToAction("MyProducts");
        }


    }
}