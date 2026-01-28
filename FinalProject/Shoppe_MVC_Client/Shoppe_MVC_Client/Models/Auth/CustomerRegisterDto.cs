using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class CustomerRegisterDto:AccountRegisterDto
    {
        public string CustomerName { get; set; }
    }
}