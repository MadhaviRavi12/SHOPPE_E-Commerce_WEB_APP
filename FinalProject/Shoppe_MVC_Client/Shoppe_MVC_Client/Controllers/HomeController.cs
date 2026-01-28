using Shoppe_MVC_Client.Services;
using Shoppe_MVC_Client.Models;
using Shoppe_MVC_Client.Models.Auth;
using Shoppe_MVC_Client.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Shoppe_MVC_Client.Controllers
{

    public class HomeController : Controller
    {
        private readonly CustomerApi _cust = new CustomerApi();

        public async Task<ActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                Products = await _cust.GetHomeProductsAsync(),
                SearchText = ""

            };


            return View(vm);
        }


        [HttpGet]
        public async Task<ActionResult> Search(string q, string sort)
        {
           
            var products = string.IsNullOrWhiteSpace(q)
                ? await _cust.GetHomeProductsAsync()
                : await _cust.SearchAsync(q);

            var normalized = (sort ?? "").ToLowerInvariant();
            switch (normalized)
            {
                case "name_asc":
                    products = products.OrderBy(p => p.ProductName).ToList();
                    break;

                case "price_asc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:

                    break;
            }

            var vm = new HomeViewModel
            {
                Products = products,
                SearchText = q ?? string.Empty,
                Sort = normalized
            };

            return View(vm);   
        }

    }
}
