using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class RetailerRegisterDto:AccountRegisterDto
    {
        
            public string RetailerName { get; set; }
            public string BusinessName { get; set; }
        
    }
}