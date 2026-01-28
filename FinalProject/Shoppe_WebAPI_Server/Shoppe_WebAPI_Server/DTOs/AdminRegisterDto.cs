using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class AdminRegisterDto:AccountRegisterDto
    {
        public string AdminName { get; set; }
    }
}