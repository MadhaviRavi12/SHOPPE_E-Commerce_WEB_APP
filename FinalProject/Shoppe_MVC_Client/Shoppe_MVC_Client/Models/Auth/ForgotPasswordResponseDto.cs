using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.Models.Auth
{
    public class ForgotPasswordResponseDto
    {

        public string Message { get; set; }
        public Guid ResetToken { get; set; }

    }
}