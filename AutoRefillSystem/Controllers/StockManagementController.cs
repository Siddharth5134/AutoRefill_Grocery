using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;

namespace AutoRefillSystem.Controllers
{
    [RoleAuthorize("ShopOwner")]
    public class StockManagementController : Controller
    {
        private readonly IShopProductService _shopProductService;
        private readonly IProductService _productService;
        private readonly IStockInService _stockInService;
        private readonly ISaleTransactionService _saleService;
        private readonly IOrderIntelligenceService _intelService;

        public StockManagementController(IShopProductService shopProductService,
                                         IProductService productService,
                                         IStockInService stockInService,
                                         ISaleTransactionService saleService,
                                         IOrderIntelligenceService intelService)
        {
            if (shopProductService == null) throw new ArgumentNullException("shopProductService");
            if (productService == null) throw new ArgumentNullException("productService");
            if (stockInService == null) throw new ArgumentNullException("stockInService");
            if (saleService == null) throw new ArgumentNullException("saleService");
            if (intelService == null) throw new ArgumentNullException("intelService");

            _shopProductService = shopProductService;
            _productService     = productService;
            _stockInService     = stockInService;
            _saleService        = saleService;
            _intelService       = intelService;
        }

        // ── GET /StockManagement/MyProducts ─────────────────────────
        [HttpGet]
        public ActionResult MyProducts()
        {
            int shopId = GetShopId();
            if (shopId == 0) return RedirectToAction("Login", "Auth");

            var result = _shopProductService.GetShopProducts(shopId);

            var rows = new List<ShopProductRowViewModel>();
            if (result.IsSuccess)
            {
                foreach (var sp in result.Data)
                {
                    rows.Add(new ShopProductRowViewModel
                    {
                        IShopProductID    = sp.IShopProductID,
                        VProductName      = sp.VProductName,
                        VCategory         = sp.VCategory,
                        ICurrentStock     = (int)sp.DCurrentStock,
                        IReorderPoint     = (int)sp.DReorderPoint,
                        IMinimumStock     = sp.IMinimumStock,
                        IMaximumStock     = sp.IMaximumStock,
                        DVDefaultUnitPrice = sp.DVDefaultUnitPrice,
                        IsLowStock        = sp.DCurrentStock <= sp.DReorderPoint
                    });
                }
            }

            var model = new MyProductsViewModel
            {
                Products      = rows,
                ShopID        = shopId,
                TotalCount    = rows.Count
            };
            
            // Recalculating LowStockCount simply for VS 2012 compatibility
            int lowCount = 0;
            foreach(var r in rows) 
            {
                if(r.IsLowStock) lowCount++;
            }
            model.LowStockCount = lowCount;

            return View(model);
        }

        // ── GET /StockManagement/AddProduct ─────────────────────────
        [HttpGet]
        public ActionResult AddProduct(int? categoryId)
        {
            var model = BuildAddProductViewModel(categoryId);
            return View(model);
        }

        // ── POST /StockManagement/AddProduct ────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddProduct(AddProductToShopViewModel model)
        {
            if (!ModelState.IsValid)
            {
                int? catId = null;
                int tempId;
                if (!string.IsNullOrEmpty(model.SelectedCategory) && int.TryParse(model.SelectedCategory, out tempId))
                    catId = tempId;

                model.ProductOptions  = GetProductOptions(catId);
                model.CategoryOptions = GetCategoryOptions();
                return View(model);
            }

            int shopId = GetShopId();
            var result = _shopProductService.AddProductToShop(
                shopId,
                model.IProductID,
                model.IInitialStock,
                model.IReorderPoint,
                model.IMinimumStock,
                model.IMaximumStock
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                int? catId = null;
                int tempId;
                if (!string.IsNullOrEmpty(model.SelectedCategory) && int.TryParse(model.SelectedCategory, out tempId))
                    catId = tempId;

                model.ProductOptions  = GetProductOptions(catId);
                model.CategoryOptions = GetCategoryOptions();
                return View(model);
            }

            TempData["SuccessMessage"] = "Product added to your shop inventory!";
            return RedirectToAction("MyProducts");
        }

        // ── GET /StockManagement/RecordStockIn ──────────────────────
        [HttpGet]
        public ActionResult RecordStockIn(int? shopProductId)
        {
            int shopId = GetShopId();
            var model = new RecordStockInViewModel
            {
                DTStockInDate    = DateTime.Today,
                ShopProductOptions = GetShopProductOptions(shopId)
            };

            // Pre-select if product ID passed
            if (shopProductId.HasValue)
                model.IShopProductID = shopProductId.Value;

            return View(model);
        }

        // ── POST /StockManagement/RecordStockIn ─────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RecordStockIn(RecordStockInViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ShopProductOptions = GetShopProductOptions(GetShopId());
                return View(model);
            }

            var result = _stockInService.RecordStockIn(
                model.IShopProductID,
                model.IQuantityAdded,
                model.DTStockInDate,
                model.VNotes
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.ShopProductOptions = GetShopProductOptions(GetShopId());
                return View(model);
            }

            TempData["SuccessMessage"] = "Stock receipt recorded! Inventory updated.";
            return RedirectToAction("MyProducts");
        }

        // ── GET /StockManagement/StockInHistory ─────────────────────
        [HttpGet]
        public ActionResult StockInHistory()
        {
            int shopId = GetShopId();
            var result = _stockInService.GetStockInByShop(shopId);

            var rows = new List<StockInRowViewModel>();
            if (result.IsSuccess)
            {
                foreach (var si in result.Data)
                {
                    rows.Add(new StockInRowViewModel
                    {
                        IStockInID     = si.IStockInID,
                        VProductName   = si.VProductName,
                        IQuantityAdded = (int)si.DQuantity, // Mapping DQuantity to IQuantityAdded
                        DTStockInDate  = si.DStockInDate,   // Mapping DStockInDate to DTStockInDate
                        VNotes         = si.VNotes
                    });
                }
            }

            var model = new StockInHistoryViewModel
            {
                Records = rows,
                ShopID  = shopId
            };

            return View(model);
        }

        // ── GET /StockManagement/RecordSale ─────────────────────────
        [HttpGet]
        public ActionResult RecordSale(int? shopProductId)
        {
            int shopId = GetShopId();
            var model = new RecordSaleViewModel
            {
                ShopProductOptions = GetShopProductOptions(shopId)
            };
            if (shopProductId.HasValue)
                model.IShopProductID = shopProductId.Value;

            return View(model);
        }

        // ── POST /StockManagement/RecordSale ────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RecordSale(RecordSaleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ShopProductOptions = GetShopProductOptions(GetShopId());
                return View(model);
            }

            var result = _saleService.RecordSale(
                model.IShopProductID,
                model.DQuantitySold,
                model.DSaleDate,
                null, // Use default price from shop product
                model.VNotes
            );

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                model.ShopProductOptions = GetShopProductOptions(GetShopId());
                return View(model);
            }

            TempData["SuccessMessage"] = "Sale recorded successfully!";
            return RedirectToAction("MyProducts");
        }

        // ── GET /StockManagement/SaleHistory ─────────────────────────
        [HttpGet]
        public ActionResult SaleHistory()
        {
            int shopId = GetShopId();
            var result = _saleService.GetRecentSalesByShop(shopId, 100);

            var rows = new List<SaleRowViewModel>();
            if (result.IsSuccess)
            {
                foreach (var s in result.Data)
                {
                    rows.Add(new SaleRowViewModel
                    {
                        ISaleID         = s.ISaleID,
                        VProductName    = "Product #" + s.IShopProductID, // Normally join to get name
                        DQuantitySold   = s.DQuantitySold,
                        DSaleDate       = s.DSaleDate,
                        DUnitPrice      = s.DUnitPrice,
                        DStockAfterSale = s.DStockAfterSale,
                        VNotes          = s.VNotes
                    });
                }
            }

            var model = new SaleHistoryViewModel
            {
                Sales  = rows,
                ShopID = shopId
            };
            return View(model);
        }

        // ── POST /StockManagement/RunIntelligence ───────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RunIntelligence()
        {
            int shopId = GetShopId();
            var result = _intelService.RecalculateAllForShop(shopId);

            if (result.IsSuccess)
                TempData["SuccessMessage"] = "Intelligence engine finished! Updated metrics for " + result.Data + " products.";
            else
                TempData["ErrorMessage"] = result.ErrorMessage;

            return RedirectToAction("MyProducts");
        }

        // ── POST /StockManagement/RemoveProduct ─────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveProduct(int shopProductId)
        {
            var result = _shopProductService.RemoveProductFromShop(shopProductId);

            if (!result.IsSuccess)
                TempData["ErrorMessage"] = result.ErrorMessage;
            else
                TempData["SuccessMessage"] = "Product removed from your shop inventory.";

            return RedirectToAction("MyProducts");
        }

        // ── HELPERS ─────────────────────────────────────────────────
        private int GetShopId()
        {
            return Session["ShopID"] != null ? Convert.ToInt32(Session["ShopID"]) : 0;
        }

        private AddProductToShopViewModel BuildAddProductViewModel(int? categoryId)
        {
            return new AddProductToShopViewModel
            {
                IReorderPoint    = 10,
                IMinimumStock    = 5,
                IMaximumStock    = 100,
                SelectedCategory = categoryId.HasValue ? categoryId.Value.ToString() : "",
                ProductOptions   = GetProductOptions(categoryId),
                CategoryOptions  = GetCategoryOptions()
            };
        }

        private List<SelectListItem> GetProductOptions(int? categoryId)
        {
            List<Product> products;

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                var r = _productService.GetProductsByCategory(categoryId.Value);
                products = r.IsSuccess ? r.Data : new List<Product>();
            }
            else
            {
                var r = _productService.GetAllProducts();
                products = r.IsSuccess ? r.Data : new List<Product>();
            }

            var list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "-- Select Product from Catalog --", Value = "" });
            foreach (var p in products)
                list.Add(new SelectListItem
                {
                    Text  = p.VProductName + " (Ref: ₹" + p.DVDefaultUnitPrice.ToString("0.00") + ")",
                    Value = p.IProductID.ToString()
                });

            return list;
        }

        private List<SelectListItem> GetCategoryOptions()
        {
            var result = _productService.GetAllCategories();
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "All Product Categories", Value = "" });

            if (result.IsSuccess)
                foreach (var cat in result.Data)
                    list.Add(new SelectListItem { Text = cat.VCategoryName, Value = cat.ICategoryID.ToString() });

            return list;
        }

        private List<SelectListItem> GetShopProductOptions(int shopId)
        {
            var result = _shopProductService.GetShopProducts(shopId);
            var list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "-- Select Your Product --", Value = "" });

            if (result.IsSuccess)
                foreach (var sp in result.Data)
                    list.Add(new SelectListItem
                    {
                        Text  = sp.VProductName + " (Current Stock: " + sp.DCurrentStock.ToString("0") + ")",
                        Value = sp.IShopProductID.ToString()
                    });

            return list;
        }
    }
}
