using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class LoginResponseDto
    {

        public string Token { get; set; }
        public int Role { get; set; }      // 1=Admin,2=Retailer,3=Customer
        public int AccountId { get; set; }

    }
}