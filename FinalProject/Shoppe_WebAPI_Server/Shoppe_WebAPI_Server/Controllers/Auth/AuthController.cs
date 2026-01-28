using Microsoft.IdentityModel.Tokens;
using Shoppe_WebAPI_Server.DTOs.Auth;
using Shoppe_WebAPI_Server.Helpers;
using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Policy;
using System.Text;
using System.Web.Http;


// have to install some packages before creating this controller

//Microsoft.Owin
//Microsoft.Owin.Host.SystemWeb
//Microsoft.Owin.Security
//Microsoft.Owin.Security.Jwt
//Microsoft.Owin.Security.OAuth
//System.IdentityModel.Tokens.Jwt


namespace Shoppe_WebAPI_Server.Controllers.Auth
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(LoginRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid login data");

            var account = db.Accounts
                .FirstOrDefault(a => a.Email == request.Email);

            if(account==null)
            {
                return Unauthorized();
            }

            
            string incomingHash = PasswordHelper.HashPassword(request.Password);
            if(account.PasswordHash!=request.Password && account.PasswordHash!=incomingHash)
            {
                return Unauthorized();
            }

            var token = GenerateJwtToken(account);

            return Ok(new
            {
                Token = token,
                Role = account.RoleType,
                AccountId = account.AccountId
            });
        }

        private string GenerateJwtToken(Account account)
        {
            var secretKey = ConfigurationManager.AppSettings["JwtSecret"];
            var issuer = ConfigurationManager.AppSettings["JwtIssuer"];
            var audience = ConfigurationManager.AppSettings["JwtAudience"];

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, account.AccountId.ToString()),
                new Claim(ClaimTypes.Email, account.Email),
                new Claim(ClaimTypes.Role, account.RoleType.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
