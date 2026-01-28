using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class AccountRegisterDto
    {
       
        public string Email { get; set; }
        public string Password { get; set; }
        public string Mobile {  get; set; }
        public string Address { get; set; }
    }
}