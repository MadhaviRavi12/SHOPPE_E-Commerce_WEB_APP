using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class ProductAddRequest
    {
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int RetailerId { get; set; }
        
        public string ImageUrl { get; set; }

    }
}