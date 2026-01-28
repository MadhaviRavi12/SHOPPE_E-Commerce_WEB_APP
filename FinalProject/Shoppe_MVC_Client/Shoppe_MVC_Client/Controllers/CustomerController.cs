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
    [AuthorizeJwt(RolesRequired = new[] { 3 })]
    public class CustomerController : Controller
    {

        private readonly CustomerApi _api = new CustomerApi();

        public async Task<ActionResult> Dashboard()
        {
            var api = new CustomerApi();
            var accountId = (int)Session["AccountId"];

            var profile = await api.GetProfileAsync(accountId); 
            var orders = await api.GetOrdersAsync(profile.CustomerId);
            var wishlist = await api.GetWishlistAsync(profile.CustomerId);
            var compare = await api.GetCompareAsync(profile.CustomerId);
            var cart = await api.GetCartAsync(profile.CustomerId);

            var vm = new CustomerDashboardVm
            {
                Profile = profile,
                RecentOrders = orders?.OrderByDescending(o => o.OrderDate).Take(5).ToList() ?? new List<OrderBriefDto>(),
                WishlistCount = wishlist?.Count ?? 0,
                CompareCount = compare?.Count ?? 0,
                CartCount = cart?.Count ?? 0,
                WishlistPreview = wishlist?.Take(4).ToList() ?? new List<WishlistItemDto>(),
                ComparePreview = compare?.Take(4).ToList() ?? new List<CompareProductDto>(),
                CartPreview = cart?.Take(4).ToList() ?? new List<CartItemDto>()
            };

            return View(vm);
        }


        public async Task<ActionResult> Orders()
        {
           
            var accountIdObj = Session["AccountId"];

            if (accountIdObj == null) return RedirectToAction("CustomerLogin", "Auth");

            var accountId = (int)accountIdObj;

            var profile = await _api.GetProfileAsync(accountId);

            if (profile == null)
            {
                TempData["Err"] = "Unable to load your profile.";
                return RedirectToAction("Dashboard");
            }


            var orders = await _api.GetOrdersAsync(profile.CustomerId);

            if (orders != null) orders = orders.OrderByDescending(o => o.OrderDate).ToList();

            return View(orders);
        }


        public async Task<ActionResult> Wishlist()
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            var list = await _api.GetWishlistAsync(profile.CustomerId);
            return View(list);
        }


        public async Task<ActionResult> Compare()
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            var list = await _api.GetCompareAsync(profile.CustomerId);
            return View(list);
        }


        public async Task<ActionResult> Cart()
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            var cart = await _api.GetCartAsync(profile.CustomerId);
            return View(cart);
        }


        [HttpPost]
        public async Task<ActionResult> AddToCart(int productId, int qty = 1)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.AddToCartAsync(profile.CustomerId, productId, qty);
            return RedirectToAction("Cart");
        }


        [HttpPost]
        public async Task<ActionResult> AddToWishlist(int productId)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.AddToWishlistAsync(profile.CustomerId, productId);
            return RedirectToAction("Wishlist");
        }
        [HttpPost]
        public async Task<ActionResult> RemoveWishlist(int productId)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.RemoveWishlistAsync(profile.CustomerId, productId);
            return RedirectToAction("Wishlist");
        }


        [HttpPost]
        public async Task<ActionResult> AddToCompare(int productId)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            var res = await _api.AddToCompareAsync(profile.CustomerId, productId);

            if (!res.IsSuccessStatusCode)
                TempData["Err"] = "Failed to add for comparison (max 4 or already added).";

            return RedirectToAction("Compare");
        }


        [HttpPost]
        public async Task<ActionResult> RemoveFromCompare(int productId)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.RemoveFromCompareAsync(profile.CustomerId, productId);
            return RedirectToAction("Compare");
        }


        [HttpPost]
        public async Task<ActionResult> PlaceOrder()
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.PlaceOrderAsync(profile.CustomerId);
            return RedirectToAction("Orders");
        }



        [HttpGet]
        public async Task<ActionResult> Track(int id) 
        {
            
            if (id <= 0)
            {
                TempData["Err"] = "Invalid order id.";
                return RedirectToAction("Orders");
            }

            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId); 

            
            var myOrders = await _api.GetOrdersAsync(profile.CustomerId);
            if (myOrders == null || !myOrders.Any(o => o.OrderId == id))
            {

                TempData["Err"] = "Order not found or you don't have access.";
                return RedirectToAction("Orders");
            }

           
            var timeline = await _api.TrackOrderAsync(id); 
            return View(timeline); 
        }


        [HttpPost]
        public async Task<ActionResult> UpdateCart(int productId, int qty)
        {
            var accountId = (int)Session["AccountId"];
            var profile = await _api.GetProfileAsync(accountId);
            await _api.UpdateCartAsync(profile.CustomerId, productId, qty); 
            return RedirectToAction("Cart");
        }


    }
}