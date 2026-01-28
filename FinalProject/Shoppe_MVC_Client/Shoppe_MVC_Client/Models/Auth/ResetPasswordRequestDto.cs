using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class ResetPasswordRequestDto
    {

        public Guid ResetToken { get; set; }
        public string NewPassword { get; set; }

    }
}