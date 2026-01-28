using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class ProductSearchDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description   { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsOutOfStock { get; set; }
        public string CategoryName { get; set; }
        public string RetailerName  { get; set; }

    }
}