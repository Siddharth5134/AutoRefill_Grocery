using System;
using System.Web.Mvc;
using System.Web.Security;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.BusinessLogicLayer.Helpers;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;

namespace AutoRefillSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IShopService  _shopService;

        public AuthController(IAdminService adminService, IShopService shopService)
        {
            if (adminService == null)
            {
                throw new ArgumentNullException("adminService");
            }
            if (shopService == null)
            {
                throw new ArgumentNullException("shopService");
            }
            _adminService = adminService;
            _shopService  = shopService;
        }

        // ── GET /Auth/Login ───────────────────────────────────────
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login()
        {
            // Fix for CSRF token mismatch: if user is logged in via cookie but session is gone, 
            // clear the old cookie and force a fresh anonymous page load.
            if (User.Identity.IsAuthenticated && !SessionHelper.IsLoggedIn())
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login");
            }

            // Already logged in? Send to right dashboard
            if (SessionHelper.IsAdmin())     return RedirectToAction("Index", "Admin");
            if (SessionHelper.IsShopOwner()) return RedirectToAction("Dashboard", "ShopOwner");

            return View(new LoginViewModel());
        }

        // ── POST /Auth/Login ──────────────────────────────────────
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ── 1. Try Admin table first ──────────────────────────
            var adminResult = _adminService.AuthenticateAdmin(model.VEmail, model.VPassword);
            if (adminResult.IsSuccess)
            {
                SessionHelper.UserRole   = "Admin";
                SessionHelper.AdminId    = adminResult.Data.IAdminID;
                SessionHelper.AdminEmail = adminResult.Data.VEmail;
                
                FormsAuthentication.SetAuthCookie("Admin_" + adminResult.Data.IAdminID, model.RememberMe);
                return RedirectToAction("Index", "Admin");
            }

            // ── 2. Try Shop table (ShopOwner) ─────────────────────
            var shopResult = _shopService.AuthenticateShopOwner(model.VEmail, model.VPassword);
            if (shopResult.IsSuccess)
            {
                SessionHelper.UserRole       = "ShopOwner";
                SessionHelper.ShopId         = shopResult.Data.IShopID;
                SessionHelper.ShopOwnerName  = shopResult.Data.VOwnerName;
                SessionHelper.ShopName       = shopResult.Data.VShopName;
                
                FormsAuthentication.SetAuthCookie("ShopOwner_" + shopResult.Data.IShopID, model.RememberMe);
                return RedirectToAction("Dashboard", "ShopOwner");
            }

            // ── 3. Neither matched ────────────────────────────────
            ModelState.AddModelError("", "Incorrect Credentials or Unauthorized Access. Please check your email and password.");
            return View(model);
        }

        // ── POST /Auth/Logout ─────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            SessionHelper.ClearSession();
            return RedirectToAction("Login");
        }
    }
}
