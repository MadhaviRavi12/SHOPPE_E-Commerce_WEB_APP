using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class RetailerRegisterDto:AccountRegisterDto
    {
        public string RetailerName { get; set; }
        public string BusinessName { get; set; }
    }
}