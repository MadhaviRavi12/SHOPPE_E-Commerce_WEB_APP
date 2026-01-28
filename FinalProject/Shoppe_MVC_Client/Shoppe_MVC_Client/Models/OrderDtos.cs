using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models
{

    public class OrderBriefDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; }
    }

    public class OrderTimelineDto
    {
        public string OrderStatus { get; set; }
        public DateTime StatusDate { get; set; }
        public string Remarks { get; set; }
    }


}