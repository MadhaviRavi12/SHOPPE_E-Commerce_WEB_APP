using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.Models;
using Shoppe_WebAPI_Server.Helpers;
using Shoppe_WebAPI_Server.DTOs;
using System.Xml;
using Antlr.Runtime.Tree;
using System.Security.Cryptography;


namespace Shoppe_WebAPI_Server.Controllers
{
    [RoutePrefix("api/account")]
    public class AccountController : ApiController
    {
        private ShoppeDBEntities7 db = new ShoppeDBEntities7();

        private string GetRoleName(int roleType)
        {
            switch (roleType)
            {
                case 1:
                    return "Admin";
                case 2:
                    return "Retailer";
                case 3:
                    return "Customer";
                default:
                    return "Unknown";
            }
        }

        //customer signup
        [HttpPost]
        [Route("register/customer")]
        public IHttpActionResult RegisterCustomer(CustomerRegisterDto dto)
        {
            string hash = PasswordHelper.HashPassword(dto.Password);

            var result = db.sp_Account_Register(
                dto.Email,
                hash,
                dto.Mobile,
                dto.Address,
                3).FirstOrDefault();

            int accountId = Convert.ToInt32(result);

            db.Customers.Add(new Models.Customer
            {
                AccountId = accountId,
                CustomerName = dto.CustomerName
            });

            db.SaveChanges();

            return Ok("Customer Registration Successful");
        }

        //retailer singup
        [HttpPost]
        [Route("register/retailer")]
        public IHttpActionResult RegisterRetailer(RetailerRegisterDto dto)
        {
            string hash = PasswordHelper.HashPassword(dto.Password);

            var result = db.sp_Account_Register(
                dto.Email,
                hash,
                dto.Mobile,
                dto.Address,
                2
                ).FirstOrDefault();

            int accountId = Convert.ToInt32(result);

            db.Retailers.Add(new Models.Retailer
            {
                AccountId=accountId,
                RetailerName=dto.RetailerName,
                BusinessName=dto.BusinessName
            });

            db.SaveChanges();

            return Ok("Retailer registration successful. Wait for admin approval");
        }

        //admin signup
        [HttpPost]
        [Route("register/admin")]
        public IHttpActionResult RegisterAdmin(AdminRegisterDto dto)
        {
            string hash = PasswordHelper.HashPassword(dto.Password);

            var result = db.sp_Account_Register(
                dto.Email,
                hash,
                dto.Mobile,
                dto.Address,
                1
                ).FirstOrDefault();

            int accountId = Convert.ToInt32(result);

            db.Admins.Add(new Models.Admin
            {
                AccountId = accountId,
                AdminName = dto.AdminName
            });

            db.SaveChanges();

            return Ok("Admin Registration Successful");
        }

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login (LoginDto dto)
        {
            string hash = PasswordHelper.HashPassword(dto.Password);

            var result = db.sp_Account_Login(
                dto.Email,
                hash
                ).FirstOrDefault();

            if (result == null)
                return Unauthorized();

            if(result.RoleType==2 && result.RetailerApproved!=true)
            {
                return Ok(new LoginResponseDto
                {
                    Message = "Retailer is not approved by admin yet",
                    IsApproved = false,
                    RoleType=2
                });
            }

            return Ok(new LoginResponseDto
            {
                AccountId = result.AccountId,
                RoleType = result.RoleType,
                RoleName = GetRoleName(result.RoleType),
                IsApproved = true,
                Message = "Login Successful"
            });
        }
        
    }
}
