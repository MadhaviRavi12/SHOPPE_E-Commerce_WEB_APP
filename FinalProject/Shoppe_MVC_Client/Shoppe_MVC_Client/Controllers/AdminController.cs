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
    [AuthorizeJwt(RolesRequired = new[] { 1 })]
    public class AdminController : Controller
    {

        private readonly AdminApi _api;
        public AdminController()
        {
                       _api = new AdminApi();
        }

        public async Task<ActionResult> Dashboard()
        {

            var api = new AdminApi();
            var stats = await api.GetStatsAsync();

            // Optional: load a few recent orders and pending previews
            var orders = await api.GetAllOrdersAsync();
            var pendingRetailers = await api.GetPendingRetailersAsync();

            var pendingProducts = await api.GetPendingProductsAsync();

           

            var vm = new AdminDashboardVm 
            {
                Stats = stats,
                RecentOrders = orders?.Take(5).ToList() ?? new List<AdminOrderDto>(),

                PendingRetailersPreview = pendingRetailers?.Take(5).ToList() ?? new List<PendingRetailerDto>(),
                PendingProductsPreview = pendingProducts?.Take(5).ToList() ?? new List<PendingProductDto>()
            };
            return View(vm);

        }

        [HttpGet]
        public async Task<ActionResult> PendingRetailers()
        {

            if (Session["Jwt"] == null || (Session["Role"]?.ToString() != "1"))
                return RedirectToAction("AdminLogin", "Auth");

            var list = await _api.GetPendingRetailersAsync();
            return View(list);
        }


        [HttpPost]
        public async Task<ActionResult> ApproveRetailer(int id)
        {
            await _api.ApproveRetailerAsync(id);
            return RedirectToAction("PendingRetailers");
        }

        [HttpGet]
        public async Task<ActionResult> PendingProducts()
        {
            var list = await _api.GetPendingProductsAsync();
            return View(list);
        }


        [HttpPost]
        public async Task<ActionResult> ApproveProduct(int productId, bool approve = true)
        {
            await _api.ApproveProductAsync(productId, approve);
            return RedirectToAction("PendingProducts");
        }

        public async Task<ActionResult> Orders()
        {
            var orders = await _api.GetAllOrdersAsync();
            return View(orders);
        }


        public async Task<ActionResult> OrderDetails(int id)
        {
            var details = await _api.GetOrderDetailsAsync(id);
            return View(details);
        }


        [HttpPost]
        public async Task<ActionResult> UpdateOrderStatus(int orderId, string status, string remarks)
        {
            await _api.UpdateOrderStatusAsync(orderId, status, remarks);
            return RedirectToAction("OrderDetails", new { id = orderId });
        }


    }
}