using System.Web.Mvc;
using System.Web.Security;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.BusinessLogicLayer.Helpers;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;

namespace AutoRefillSystem.Controllers
{
    public class ShopOwnerController : Controller
    {
        private readonly IShopService        _shopService;
        private readonly IShopProductService _shopProductService;

        public ShopOwnerController(IShopService shopService, IShopProductService shopProductService)
        {
            _shopService        = shopService;
            _shopProductService = shopProductService;
        }

        [RoleAuthorize("ShopOwner")]
        [HttpGet]
        public ActionResult Dashboard()
        {
            int shopId = GetShopId();
            if (shopId == 0) return RedirectToAction("Login", "Auth");

            int idValue = shopId;
            var shopResult = _shopService.GetShopById(idValue);

            if (!shopResult.IsSuccess)
            {
                FormsAuthentication.SignOut();
                SessionHelper.ClearSession();
                return RedirectToAction("Login", "Auth");
            }

            var shop = shopResult.Data;
            int totalProducts = 0;
            int lowStockCount = 0;

            var totalResult = _shopProductService.GetTotalProductCount(idValue);
            if (totalResult.IsSuccess) totalProducts = totalResult.Data;

            var lowResult = _shopProductService.GetLowStockCount(idValue);
            if (lowResult.IsSuccess) lowStockCount = lowResult.Data;

            var model = new ShopOwnerDashboardViewModel
            {
                IShopID            = shop.IShopID,
                VShopName          = shop.VShopName,
                VOwnerName         = shop.VOwnerName,
                VEmail             = shop.VEmail,
                VCity              = shop.VCity,
                VPhone             = shop.VPhone,
                TotalProducts      = totalProducts,
                LowStockCount      = lowStockCount,
                TodaySalesCount    = 0,   // Implementation for Day 4
                PendingOrdersCount = 0    // Implementation for Day 5-6
            };

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Register()
        {
            if (SessionHelper.IsShopOwner())
                return RedirectToAction("Dashboard");
            return View(new ShopOwnerRegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(ShopOwnerRegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = _shopService.RegisterShop(
                model.VOwnerName, model.VEmail, model.VPassword,
                model.VShopName, model.VAddress, model.VCity,
                model.VPhone, model.VGSTNumber
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Account created! Please login.";
            return RedirectToAction("Login", "Auth");
        }

        private int GetShopId()
        {
            return SessionHelper.ShopId ?? 0;
        }
    }
}
