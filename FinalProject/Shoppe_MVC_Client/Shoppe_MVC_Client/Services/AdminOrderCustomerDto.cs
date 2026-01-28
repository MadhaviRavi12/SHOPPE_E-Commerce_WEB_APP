using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class AdminOrderCustomerDto
    {
        public int CustomerId { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}