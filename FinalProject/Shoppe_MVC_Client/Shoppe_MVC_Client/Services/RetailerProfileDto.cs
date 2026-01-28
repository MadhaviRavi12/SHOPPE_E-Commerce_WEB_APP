using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class RetailerProfileDto
    {
        public int RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string BusinessName { get; set; }
        public bool IsApproved { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}