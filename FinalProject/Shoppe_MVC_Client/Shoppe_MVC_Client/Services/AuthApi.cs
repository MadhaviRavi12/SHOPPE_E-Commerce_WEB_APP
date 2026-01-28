using Shoppe_MVC_Client.Models.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class AuthApi:ApiClient
    {

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto req)
        {
            var res = await PostAsync("api/auth/login", req);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<LoginResponseDto>();
        }

        public async Task<HttpResponseMessage> RegisterCustomerAsync(CustomerRegisterDto dto)
            => await PostAsync("api/account/register/customer", dto);


        public async Task<HttpResponseMessage> RegisterRetailerAsync(RetailerRegisterDto dto)
                    => await PostAsync("api/account/register/retailer", dto);


        public async Task<HttpResponseMessage> RegisterAdminAsync(AdminRegisterDto dto)
        {
           


            return await PostAsync<Shoppe_MVC_Client.Models.Auth.AdminRegisterDto>(
                "api/account/register/admin",
                dto
            );


        }




        public async Task<string> CreatePasswordResetTokenAsync(string email)
        {
            
            var req = new ForgetPasswordRequestDto { Email = email };

            var res = await PostAsync("api/auth/password/forgot", req);
            res.EnsureSuccessStatusCode();

           
            var dto = await res.Content.ReadAsAsync<ForgotPasswordResponseDto>();
            return dto.ResetToken.ToString();  
        }

        public async Task<bool> ResetPasswordAsync(Guid token, string newPassword)
        {
            var req = new ResetPasswordRequestDto
            {
                ResetToken = token,
                NewPassword = newPassword
            };

            var res = await PostAsync("api/auth/password/reset", req);
            return res.IsSuccessStatusCode;
        }





    }
}