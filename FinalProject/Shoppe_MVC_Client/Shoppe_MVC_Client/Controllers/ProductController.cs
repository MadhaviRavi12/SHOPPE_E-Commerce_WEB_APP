using Shoppe_MVC_Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Shoppe_MVC_Client.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductsApi _api = new ProductsApi();



        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            if (id <= 0) return RedirectToAction("Index", "Home");
            var product = await _api.GetDetailsAsync(id);
            if (product == null) return RedirectToAction("Index", "Home");
            return View(product);
        }

    }
}