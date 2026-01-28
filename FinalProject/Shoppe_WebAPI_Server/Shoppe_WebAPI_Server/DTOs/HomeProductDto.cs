using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class HomeProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsOutOfStock { get; set; } = false;
        public string CategoryName { get; set; }
    }
}