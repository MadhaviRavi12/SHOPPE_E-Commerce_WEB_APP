using Shoppe_WebAPI_Server.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Shoppe_WebAPI_Server.DTOs;
using Shoppe_WebAPI_Server.DTOs.Auth;


namespace Shoppe_WebAPI_Server.Controllers.Auth
{
    [RoutePrefix("api/register")]
    public class RegisterController : ApiController
    {
        private readonly ShoppeDBEntities7 db = new ShoppeDBEntities7();

        [HttpPost]
        [Route("customer")]
        public IHttpActionResult RegisterCustomer(CustomerRegisterDto request)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest("Invalid registration data");
            }

            try
            {
                var result = db.sp_Account_Register(
                    
                    request.Email,
                    request.Password,
                    request.Mobile,
                    request.Address,
                    3 // RoleType = Customer
                ).FirstOrDefault();

                int accountId = Convert.ToInt32(result);

                db.Customers.Add(new Models.Customer
                {
                    AccountId = accountId,
                    CustomerName= request.CustomerName

                });

                db.SaveChanges();

                return Ok("Customer Registered successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("retailer")]
        public IHttpActionResult RegisterRetailer(RetailerRegisterDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid registration data");

            try
            {
                var result = db.sp_Account_Register(
                    request.Email,
                    request.Password,
                    request.Mobile,
                    request.Address,
                    2 // RoleType = Retailer
                ).FirstOrDefault();

                int accountId = Convert.ToInt32(result);

                db.Retailers.Add(new Models.Retailer
                {
                    AccountId=accountId,
                    RetailerName=request.RetailerName,
                    BusinessName=request.BusinessName,
                    IsApproved = false
                    
                });

                db.SaveChanges();

                return Ok("Retailer registered. Waiting for admin approval.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
