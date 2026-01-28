using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class RetailerProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsApproved { get; set; }
        public bool IsOutOfStock { get; set; }
        public string ImageUrl { get; set; }
    }
}