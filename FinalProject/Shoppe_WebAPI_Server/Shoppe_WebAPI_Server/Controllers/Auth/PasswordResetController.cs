using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.DTOs.Auth;
using Shoppe_WebAPI_Server.Helpers;
using Shoppe_WebAPI_Server.Models;

namespace Shoppe_WebAPI_Server.Controllers.Auth
{
    [RoutePrefix("api/auth/password")]
    public class PasswordResetController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpPost]
        [Route("forgot")]
        public IHttpActionResult ForgotPassword(ForgetPasswordRequestDto request)
        {
            if(string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest("Email is required");
            }

            try
            {
                var token = db.Database
                    .SqlQuery<Guid>
                    (
                    "EXEC sp_PasswordReset_CreateToken @Email",
                    new System.Data.SqlClient.SqlParameter("@Email", request.Email)
                    ).FirstOrDefault();

                return Ok(new
                {
                    Message = "OTP generated successfully",
                    ResetToken = token
                });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("reset")]
        public IHttpActionResult ResetPassword(ResetPasswordRequestDto request)
        {
            if(request.ResetToken==Guid.Empty || string.IsNullOrEmpty(request.NewPassword))
            {
                return BadRequest("Invalid request");
            }

            string hashedPassword = PasswordHelper.HashPassword(request.NewPassword);

            
            try
            {
                db.Database.ExecuteSqlCommand
                    (
                    "EXEC sp_PasswordReset_Confirm @ResetToken, @PasswordHash",
                    new System.Data.SqlClient.SqlParameter("@ResetToken", request.ResetToken),
                    new System.Data.SqlClient.SqlParameter("@PasswordHash", hashedPassword)
                    );

                return Ok("Password reset successful");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
