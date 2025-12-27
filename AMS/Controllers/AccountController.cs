using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.Web.Security;
using jdx.UserActionSecurity;
using AMS.Models;
using AMS.Helpers;
using Newtonsoft.Json;

namespace AMS.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            //dbEntities db = new dbEntities();
            //var us = db.UserProfile.ToList();

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

             
                return FormLogin(model, returnUrl);
            

        }

        private ActionResult FormLogin(LoginModel model, string returnUrl)
        {
            var ms = Membership.Provider as CustomMembership;

            var username = model.UserName;
            if (EmailHelper.IsValidEmail(username))
            {
                username = ms.GetUserNameByEmail(username);
            }


            if (ms.ValidateUser(username, model.Password))
            {
                var user = (CustomMembershipUser)Membership.GetUser(username, false);
                if (user != null)
                {
                    if (!user.IsApproved)
                    {
                        ViewBag.username = username;
                        OperationResult result = new OperationResult { Success = false, Message = "Please check your email for verification or click below to resend verification link." };
                        return View("ResendVerification", result);
                    }
                    CustomSerializeModel userModel = new Models.CustomSerializeModel()
                    {
                        FirstName = user.FirstName,
                        RoleName = user.Roles.Select(r => r.RoleName).ToList(),
                        Actions = user.Actions.Select(a => a.ActionURL).ToList()
                    };

                    string userData = JsonConvert.SerializeObject(userModel);

                    Response.Cookies.Add(getUserCookie(model, userData));
                }

                return RedirectToLocal(returnUrl);

            }

            ModelState.AddModelError("", "The username or password provided is incorrect");
            return View(model);

        }

        private HttpCookie getUserCookie(LoginModel model, string userData)
        {
            FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket
                            (
                            1, model.UserName, DateTime.Now, DateTime.Now.AddHours(8), model.RememberMe, userData
                            );

            string enTicket = FormsAuthentication.Encrypt(authTicket);
            return new HttpCookie(FormsAuthentication.FormsCookieName, enTicket);
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            try
            {
                if (Response.Cookies[FormsAuthentication.FormsCookieName] != null)
                {
                    //HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
                    //cookie.Expires = DateTime.Now.AddDays(-1d);// DateTime.Now.AddYears(-1);
                    //Response.Cookies.Add(cookie);
                    Response.Cookies[FormsAuthentication.FormsCookieName].Expires = DateTime.Now.AddDays(-1);
                }
            }
            catch (Exception ex)
            {

            }


            // FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home", null);

        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            var model = new RegisterViewModel
            {
                Password = "abc@123",
                ConfirmPassword = "abc@123"
            };
            return View(model);
        }

        [HttpPost]
        [CustomAuthorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = new OperationResult();

                MembershipCreateStatus status;
                var user = Membership.CreateUser(model.UserName, model.Password, model.Email, null, null, true, null, out status) as CustomMembershipUser;

                if (status == MembershipCreateStatus.Success)
                {
                    model.UserProfile.UserID = user.UserId;
                    using (var db = new ArchiveEntities())
                    {
                        model.UserProfile.PasswordResetTime = DateTime.Now;
                        db.UserProfile.Add(model.UserProfile);
                        db.SaveChanges();
                    }

                    //ResponseNewUserEmail(user.Email, user.UserName, user.ConfirmationToken.ToString());

                    result.Success = true;
                    //result.Message = "Account has been created successfully. An email with instruction has been sent to " + user.Email + ".";
                    var expiry = System.Web.Configuration.WebConfigurationManager.AppSettings["passExpires"];
                    result.Message = "Account has been created successfully. Please set password within " + expiry + " minutes.";
                }
                else
                {
                    result.Success = false;
                    result.Message = LoginHelper.ErrorCodeToString(status);
                }
                return View("OperationResult", result);
            }

            // If we got this far, something failed, redisplay form
            model.Password = "";
            model.ConfirmPassword = "";
            return View(model);

        }


    }
}