using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models
{
        public class WishlistItemDto
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public string ImageUrl { get; set; }
            public int RetailerId { get; set; }
            public string RetailerName { get; set; }
        }
    
}