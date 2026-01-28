using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class AdminRegisterDto:AccountRegisterDto
    {
        public string AdminName { get; set; }
    }
}