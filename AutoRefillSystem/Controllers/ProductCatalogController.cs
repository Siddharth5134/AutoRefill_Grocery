using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;
using AutoRefillSystem.BusinessLogicLayer.Helpers;

namespace AutoRefillSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class ProductCatalogController : Controller
    {
        private readonly IProductService _productService;

        public ProductCatalogController(IProductService productService)
        {
            if (productService == null)
            {
                throw new ArgumentNullException("productService");
            }
            _productService = productService;
        }

        private int CurrentAdminId
        {
            get { return SessionHelper.AdminId ?? 3; } // Fallback to a valid admin ID found in DB
        }

        // ── GET /ProductCatalog/Index  ──────────────────────────────
        [HttpGet]
        public ActionResult Index(string search, int? categoryId, int? subCategoryId, int page = 1)
        {
            const int pageSize = 8;
            var result = _productService.GetGroupedProductsPaged(page, pageSize, search, categoryId, subCategoryId);
            var pagedResult = result.IsSuccess ? result.Data : new PagedResult<ProductRowViewModel>();

            var categoriesResult = _productService.GetAllCategories();
            var categories = categoriesResult.IsSuccess ? categoriesResult.Data : new List<Category>();

            // Fetch subcategories for the filter if category is selected
            List<SubCategory> subCats = new List<SubCategory>();
            if (categoryId.HasValue)
            {
                var subResult = _productService.GetSubCategoriesByCategory(categoryId.Value);
                if (subResult.IsSuccess) subCats = subResult.Data;
            }

            var model = new ProductListViewModel
            {
                Products           = pagedResult.Items,
                SearchTerm         = search,
                SelectedCategoryID = categoryId,
                SelectedSubCategoryID = subCategoryId,
                Categories         = categories,
                SubCategories      = subCats,
                TotalCount         = pagedResult.TotalCount,
                PageNumber         = pagedResult.PageNumber,
                PageSize           = pagedResult.PageSize,
                TotalPages         = pagedResult.TotalPages
            };

            return View(model);
        }

        [HttpGet]
        public JsonResult GetSubCategories(int categoryId)
        {
            var result = _productService.GetSubCategoriesByCategory(categoryId);
            var list = new List<object>();
            if (result.IsSuccess)
            {
                foreach (var sc in result.Data)
                    list.Add(new { value = sc.ISubCategoryID, text = sc.VSubCategoryName });
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // ── GET /ProductCatalog/Create ──────────────────────────────
        [HttpGet]
        public ActionResult Create()
        {
            var model = BuildFormViewModel(null);
            return View(model);
        }

        // ── POST /ProductCatalog/Create ─────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CategoryOptions = GetCategorySelectList();
                model.SubCategoryOptions = model.ICategoryID.HasValue ? GetSubCategorySelectList(model.ICategoryID.Value) : new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };
                return View(model);
            }

            int? finalCategoryId = model.ICategoryID;

            // Handle New Category typing
            if (!string.IsNullOrWhiteSpace(model.NewCategory))
            {
                var catResult = _productService.CreateCategory(model.NewCategory.Trim(), CurrentAdminId);
                if (catResult.IsSuccess)
                {
                    finalCategoryId = catResult.Data;
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create new category: " + catResult.ErrorMessage);
                    model.CategoryOptions = GetCategorySelectList();
                    model.SubCategoryOptions = model.ICategoryID.HasValue ? GetSubCategorySelectList(model.ICategoryID.Value) : new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };
                    return View(model);
                }
            }

            var result = _productService.CreateProduct(
                model.VProductName, 
                finalCategoryId, 
                model.ISubCategoryID,
                model.DVDefaultUnitPrice, 
                CurrentAdminId,
                model.VPackSize,
                model.VUnit,
                model.VBrand
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.CategoryOptions = GetCategorySelectList();
                model.SubCategoryOptions = model.ICategoryID.HasValue ? GetSubCategorySelectList(model.ICategoryID.Value) : new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };
                return View(model);
            }

            TempData["SuccessMessage"] = "Product added to catalog!";
            return RedirectToAction("Index");
        }

        // ── GET /ProductCatalog/Edit/5 ──────────────────────────────
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var result = _productService.GetProductById(id);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = "Product not found";
                return RedirectToAction("Index");
            }

            var model = BuildFormViewModel(result.Data);
            return View(model);
        }

        // ── POST /ProductCatalog/Edit/5 ─────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.CategoryOptions = GetCategorySelectList();
                model.SubCategoryOptions = model.ICategoryID.HasValue ? GetSubCategorySelectList(model.ICategoryID.Value) : new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };
                return View(model);
            }

            int? finalCategoryId = model.ICategoryID;

            if (!string.IsNullOrWhiteSpace(model.NewCategory))
            {
                var catResult = _productService.CreateCategory(model.NewCategory.Trim(), CurrentAdminId);
                if (catResult.IsSuccess)
                    finalCategoryId = catResult.Data;
            }

            var result = _productService.UpdateProduct(
                model.IProductID, 
                model.VProductName, 
                finalCategoryId, 
                model.ISubCategoryID,
                model.DVDefaultUnitPrice, 
                CurrentAdminId,
                model.VPackSize,
                model.VUnit,
                model.VBrand
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.CategoryOptions = GetCategorySelectList();
                model.SubCategoryOptions = model.ICategoryID.HasValue ? GetSubCategorySelectList(model.ICategoryID.Value) : new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };
                return View(model);
            }

            TempData["SuccessMessage"] = "Product updated!";
            return RedirectToAction("Index");
        }

        // ── POST /ProductCatalog/Delete ─────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var result = _productService.DeleteProduct(id);

            if (!result.IsSuccess)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Product deleted from catalog.";

            return RedirectToAction("Index");
        }

        // ── HELPERS ─────────────────────────────────────────────────
        private ProductFormViewModel BuildFormViewModel(Product product)
        {
            var model = new ProductFormViewModel
            {
                CategoryOptions = GetCategorySelectList()
            };

            if (product != null)
            {
                model.IProductID          = product.IProductID;
                model.VProductName        = product.VProductName;
                model.ICategoryID         = product.ICategoryID;
                model.ISubCategoryID      = product.ISubCategoryID;
                model.DVDefaultUnitPrice  = product.DVDefaultUnitPrice;
                model.VBrand              = product.VBrand;
                model.VFlavor             = product.VFlavor;
                model.VPackSize           = product.VPackSize;
                model.VUnit               = product.VUnit;

                if (product.ICategoryID.HasValue)
                {
                    model.SubCategoryOptions = GetSubCategorySelectList(product.ICategoryID.Value);
                }
            }

            if (model.SubCategoryOptions == null) 
                model.SubCategoryOptions = new List<SelectListItem> { new SelectListItem { Text = "-- Select SubCategory --", Value = "" } };

            return model;
        }

        private List<SelectListItem> GetSubCategorySelectList(int categoryId)
        {
            var result = _productService.GetSubCategoriesByCategory(categoryId);
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "-- Select SubCategory --", Value = "" });
            if (result.IsSuccess)
            {
                foreach (var sc in result.Data)
                    list.Add(new SelectListItem { Text = sc.VSubCategoryName, Value = sc.ISubCategoryID.ToString() });
            }
            return list;
        }

        private List<SelectListItem> GetCategorySelectList()
        {
            var result = _productService.GetAllCategories();
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "-- Select Category --", Value = "" });

            if (result.IsSuccess)
            {
                foreach (var cat in result.Data)
                    list.Add(new SelectListItem { Text = cat.VCategoryName, Value = cat.ICategoryID.ToString() });
            }

            return list;
        }
    }
}
