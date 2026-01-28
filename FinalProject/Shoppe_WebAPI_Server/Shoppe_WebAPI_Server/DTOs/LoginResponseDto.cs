using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_WebAPI_Server.DTOs
{
    public class LoginResponseDto
    {
        public int AccountId { get; set; }
        public int RoleType { get; set; }
        public string RoleName { get; set; }
        public bool IsApproved { get; set; }
        public string Message { get; set; }

    }
}