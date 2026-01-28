using Shoppe_MVC_Client.Models;
using Shoppe_MVC_Client.Models.Auth;
using Shoppe_MVC_Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Shoppe_MVC_Client.Controllers
{
    public class AuthController : Controller
    {

        private readonly AuthApi _auth = new AuthApi();
        private readonly RetailerApi _retailer = new RetailerApi();

        public ActionResult RoleSelect() => View();


        public ActionResult CustomerLogin() => View();
        [HttpPost]
        public async Task<ActionResult> CustomerLogin(LoginRequestDto dto)
            => await DoLogin(dto, expectedRole: 3, successRedirect: Url.Action("Index", "Home"));

        public ActionResult CustomerRegister() => View();



        [HttpPost]
        public async Task<ActionResult> CustomerRegister(CustomerRegisterDto dto)
        {
            var res = await _auth.RegisterCustomerAsync(dto);
            if (res.IsSuccessStatusCode) TempData["Msg"] = "Registered! Please login.";
            else TempData["Err"] = "Registration failed.";

            return RedirectToAction("CustomerLogin");
        }



        // Retailer
        public ActionResult RetailerLogin() => View();

        [HttpPost]
        public async Task<ActionResult> RetailerLogin(LoginRequestDto dto)
        {

            if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            {
                TempData["Err"] = "Email and password are required.";
                return RedirectToAction("RetailerLogin");
            }

            try
            {
                var resp = await _auth.LoginAsync(dto);  // POST /api/auth/login
                if (resp.Role != 2)
                {
                    TempData["Err"] = "This login is not for retailer accounts.";
                    return RedirectToAction("RoleSelect");
                }

                Session["Jwt"] = resp.Token;
                Session["Role"] = resp.Role;
                Session["AccountId"] = resp.AccountId;


                var retailerApi = new RetailerApi();
              
                var profile = await retailerApi.GetProfileAsync(resp.AccountId);
                if (profile == null || !profile.IsApproved)
                {
                   
                    Session.Clear();
                    TempData["Err"] = "Your retailer account is pending admin approval. Please try again later.";
                    return RedirectToAction("RetailerLogin");
                }

               
                return RedirectToAction("Dashboard", "Retailer");
            }
            catch(Exception ex)
            {
                Session.Clear();
                TempData["Err"] = "Login failed. Please check your credentials."+ex.Message;
                return RedirectToAction("RetailerLogin");
            }
        }


        [HttpGet]
        public ActionResult AdminRegister()
        {
            return View(new AdminRegisterDto());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AdminRegister(AdminRegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Err"] = "Please check the details and try again.";
                return View(dto);
            }

            var res = await _auth.RegisterAdminAsync(dto);
            if (res.IsSuccessStatusCode)
            {
                TempData["Msg"] = "Admin registered successfully. Please login.";
                return RedirectToAction("AdminLogin");
            }

            
            TempData["Err"] = "Registration failed. Please try again.";
            return View(dto);
        }



        public ActionResult RetailerRegister() => View();
        [HttpPost]
        public async Task<ActionResult> RetailerRegister(RetailerRegisterDto dto)
        {

            var res = await _auth.RegisterRetailerAsync(dto);
            if (res.IsSuccessStatusCode) TempData["Msg"] = "Registered. Await admin approval before login.";
            else TempData["Err"] = "Registration failed.";
            return RedirectToAction("RetailerLogin");
        }



        public ActionResult AdminLogin() => View();
        [HttpPost]
        public async Task<ActionResult> AdminLogin(LoginRequestDto dto)
            => await DoLogin(dto, expectedRole: 1, successRedirect: Url.Action("Dashboard", "Admin"));



        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }




        private async Task<ActionResult> DoLogin(LoginRequestDto dto, int expectedRole, string successRedirect)
        {

            try
            {
                var resp = await _auth.LoginAsync(dto);
                if (resp.Role != expectedRole)
                {
                    TempData["Err"] = "You’re not allowed to login with this role here.";

                    return RedirectToAction("RoleSelect");
                }
               
                Session["Jwt"] = resp.Token; 
                Session["Role"] = resp.Role; 
                Session["AccountId"] = resp.AccountId;


               


                return Redirect(successRedirect);
            }
            catch
            {
                TempData["Err"] = "Login failed. Please check credentials.";
                return RedirectToAction("RoleSelect");
            }
        }


        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> CreateResetToken(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Json(new { ok = false, message = "Email is required." });

            try
            {
                var token = await _auth.CreatePasswordResetTokenAsync(email);
                
                return Json(new { ok = true, token });
            }

            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> DoResetPassword(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
                return Json(new { ok = false, message = "Token and new password are required." });


            try
            {
                if (!Guid.TryParse(token, out var guid))
                    return Json(new { ok = false, message = "Invalid token format." });

                var ok = await _auth.ResetPasswordAsync(guid, newPassword);
                if (!ok) return Json(new { ok = false, message = "Reset failed." });

                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

    }

}