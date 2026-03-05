using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class UserManagementController : Controller
    {
        private readonly IShopService _shopService;

        public UserManagementController(IShopService shopService)
        {
            _shopService = shopService;
        }

        [HttpGet]
        public ActionResult Index(string search, int page = 1)
        {
            const int pageSize = 10;
            var result = _shopService.GetShopsPaged(page, pageSize, search);
            var model = new UserListViewModel();

            if (result.IsSuccess)
            {
                var pagedResult = result.Data;
                model.Users = pagedResult.Items.Select(s => new UserRowViewModel
                {
                    IShopID = s.IShopID,
                    VShopName = s.VShopName,
                    VOwnerName = s.VOwnerName,
                    VEmail = s.VEmail,
                    VPhone = s.VPhone,
                    VCity = s.VCity,
                    BIsActive = s.BIsActive,
                    DTCreatedDate = s.DTCreatedDate
                }).ToList();

                model.SearchTerm = search;
                model.PageNumber = pagedResult.PageNumber;
                model.PageSize = pagedResult.PageSize;
                model.TotalCount = pagedResult.TotalCount;
                model.TotalPages = pagedResult.TotalPages;
            }
            else
            {
                model.ErrorMessage = result.ErrorMessage;
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult Create()
        {
            var model = new UserFormViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _shopService.RegisterShop(
                    model.VOwnerName, model.VEmail, model.VPassword,
                    model.VShopName, model.VAddress, model.VCity,
                    model.VPhone, model.VGSTNumber
                );

                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "New Shop Owner registered successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", result.ErrorMessage);
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var result = _shopService.GetShopById(id);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index");
            }

            var s = result.Data;
            var model = new UserFormViewModel
            {
                IShopID = s.IShopID,
                VShopName = s.VShopName,
                VOwnerName = s.VOwnerName,
                VEmail = s.VEmail,
                VPhone = s.VPhone,
                VCity = s.VCity,
                VAddress = s.VAddress,
                VGSTNumber = s.VGSTNumber,
                BIsActive = s.BIsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentResult = _shopService.GetShopById(model.IShopID);
                if (currentResult.IsSuccess)
                {
                    var shop = currentResult.Data;
                    shop.VShopName = model.VShopName;
                    shop.VOwnerName = model.VOwnerName;
                    shop.VEmail = model.VEmail;
                    shop.VPhone = model.VPhone;
                    shop.VCity = model.VCity;
                    shop.VAddress = model.VAddress;
                    shop.VGSTNumber = model.VGSTNumber;
                    shop.BIsActive = model.BIsActive;

                    // Only update password if provided
                    if (!string.IsNullOrEmpty(model.VPassword))
                    {
                        shop.VPassword = AutoRefillSystem.BusinessLogicLayer.Helpers.PasswordHelper.HashPassword(model.VPassword);
                    }

                    var updateResult = _shopService.UpdateShop(shop);
                    if (updateResult.IsSuccess)
                    {
                        TempData["SuccessMessage"] = "User details updated successfully.";
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", updateResult.ErrorMessage);
                }
                else
                {
                    ModelState.AddModelError("", "User no longer exists.");
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(int id)
        {
            var shopResult = _shopService.GetShopById(id);
            if (!shopResult.IsSuccess)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index");
            }

            var shop = shopResult.Data;
            shop.BIsActive = !shop.BIsActive;

            var updateResult = _shopService.UpdateShop(shop);
            if (updateResult.IsSuccess)
            {
                TempData["SuccessMessage"] = "User status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = updateResult.ErrorMessage;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var result = _shopService.DeleteShop(id);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "User account permanently removed from system.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete user: " + result.ErrorMessage;
            }
            return RedirectToAction("Index");
        }
    }
}
