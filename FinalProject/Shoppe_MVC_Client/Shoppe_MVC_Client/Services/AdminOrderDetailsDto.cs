using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class AdminOrderDetailsDto
    {
        public int OrderId { get; set; }
        public System.DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
        public AdminOrderCustomerDto Customer { get; set; }
        public List<AdminOrderItemDto> Items { get; set; }
    }

}