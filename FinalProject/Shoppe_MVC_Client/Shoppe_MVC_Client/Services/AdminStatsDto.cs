using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class AdminStatsDto
    {
        public int TotalCustomers { get; set; }
        public int TotalRetailers { get; set; }
        public int PendingRetailers { get; set; }
        public int PendingProducts { get; set; }
        public int TotalOrders { get; set; }
    }

}