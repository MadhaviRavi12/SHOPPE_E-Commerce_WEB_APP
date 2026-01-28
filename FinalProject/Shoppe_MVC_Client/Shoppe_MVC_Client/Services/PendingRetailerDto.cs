using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class PendingRetailerDto
    {

        public int RetailerId { get; set; }

        public string RetailerName { get; set; }
        public string BusinessName { get; set; }
        public System.DateTime? ApprovedDate { get; set; }
    }
}