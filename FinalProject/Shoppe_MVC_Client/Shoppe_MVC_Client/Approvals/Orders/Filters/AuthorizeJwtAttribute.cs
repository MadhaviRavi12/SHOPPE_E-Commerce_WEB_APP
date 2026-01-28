using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Shoppe_MVC_Client.Approvals.Orders.Filters
{
    public class AuthorizeJwtAttribute:AuthorizeAttribute
    {

        public int[] RolesRequired { get; set; } = new int[] { };



        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var jwt = httpContext.Session["Jwt"] as string;
            if (string.IsNullOrEmpty(jwt)) return false;

            if (RolesRequired?.Length > 0)
            {
                var roleObj = httpContext.Session["Role"];
                if (roleObj == null) return false;
                int role = (int)roleObj;
                return System.Array.Exists(RolesRequired, r => r == role);
            }

            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {

            filterContext.Result = new RedirectResult("/Auth/RoleSelect");
        }


    }
}