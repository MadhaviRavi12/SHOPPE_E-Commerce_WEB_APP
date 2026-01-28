using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs.Auth
{
    public class ForgetPasswordRequestDto
    {
        public string Email { get; set; }
    }
}