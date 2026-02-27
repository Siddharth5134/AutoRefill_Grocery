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
        public ActionResult Index(string search, int? categoryId)
        {
            List<Product> products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var r = _productService.SearchProducts(search);
                products = r.IsSuccess ? r.Data : new List<Product>();
            }
            else if (categoryId.HasValue)
            {
                var r = _productService.GetProductsByCategory(categoryId.Value);
                products = r.IsSuccess ? r.Data : new List<Product>();
            }
            else
            {
                var r = _productService.GetAllProducts();
                products = r.IsSuccess ? r.Data : new List<Product>();
            }

            var categoriesResult = _productService.GetAllCategories();
            var categories = categoriesResult.IsSuccess ? categoriesResult.Data : new List<Category>();

            var rows = new List<ProductRowViewModel>();
            foreach (var p in products)
            {
                rows.Add(new ProductRowViewModel
                {
                    IProductID         = p.IProductID,
                    VProductName       = p.VProductName,
                    VCategoryName      = p.VCategoryName,
                    DVDefaultUnitPrice = p.DVDefaultUnitPrice
                });
            }

            var model = new ProductListViewModel
            {
                Products           = rows,
                SearchTerm         = search,
                SelectedCategoryID = categoryId,
                Categories         = categories,
                TotalCount         = rows.Count
            };

            return View(model);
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
                    return View(model);
                }
            }

            var result = _productService.CreateProduct(model.VProductName, finalCategoryId, model.DVDefaultUnitPrice, CurrentAdminId);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.CategoryOptions = GetCategorySelectList();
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
                return View(model);
            }

            int? finalCategoryId = model.ICategoryID;

            if (!string.IsNullOrWhiteSpace(model.NewCategory))
            {
                var catResult = _productService.CreateCategory(model.NewCategory.Trim(), CurrentAdminId);
                if (catResult.IsSuccess)
                    finalCategoryId = catResult.Data;
            }

            var result = _productService.UpdateProduct(model.IProductID, model.VProductName, finalCategoryId, model.DVDefaultUnitPrice, CurrentAdminId);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.CategoryOptions = GetCategorySelectList();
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
                model.DVDefaultUnitPrice  = product.DVDefaultUnitPrice;
            }

            return model;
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
