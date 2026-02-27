using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.ViewModels
{
    // ── Add Product to Shop ────────────────────────────────────────
    public class AddProductToShopViewModel
    {
        [Required(ErrorMessage = "Please select a product")]
        [Display(Name = "Product")]
        public int IProductID { get; set; }

        [Required(ErrorMessage = "Initial stock is required")]
        [Range(0, 99999, ErrorMessage = "Initial stock must be 0 or more")]
        [Display(Name = "Initial Stock (units)")]
        public int IInitialStock { get; set; }

        [Required(ErrorMessage = "Reorder point is required")]
        [Range(0, 99999, ErrorMessage = "Reorder point must be 0 or more")]
        [Display(Name = "Reorder Point (when to order more)")]
        public int IReorderPoint { get; set; }

        [Required(ErrorMessage = "Minimum stock is required")]
        [Range(0, 99999, ErrorMessage = "Must be 0 or more")]
        [Display(Name = "Minimum Stock")]
        public int IMinimumStock { get; set; }

        [Required(ErrorMessage = "Maximum stock is required")]
        [Range(1, 99999, ErrorMessage = "Must be at least 1")]
        [Display(Name = "Maximum Stock")]
        public int IMaximumStock { get; set; }

        // For product dropdown
        public List<SelectListItem> ProductOptions { get; set; }

        // For category filter in dropdown
        public string SelectedCategory { get; set; }
        public List<SelectListItem> CategoryOptions { get; set; }

        public AddProductToShopViewModel()
        {
            IReorderPoint = 10;
            IMinimumStock = 5;
            IMaximumStock = 100;
        }
    }

    // ── My Products list ───────────────────────────────────────────
    public class MyProductsViewModel
    {
        public List<ShopProductRowViewModel> Products { get; set; }
        public int ShopID { get; set; }
        public int TotalCount { get; set; }
        public int LowStockCount { get; set; }
    }

    public class ShopProductRowViewModel
    {
        public int IShopProductID { get; set; }
        public string VProductName { get; set; }
        public string VCategory { get; set; }
        public int ICurrentStock { get; set; }
        public int IReorderPoint { get; set; }
        public int IMinimumStock { get; set; }
        public int IMaximumStock { get; set; }
        public decimal DVDefaultUnitPrice { get; set; }
        public bool IsLowStock { get; set; }   // CurrentStock <= ReorderPoint
    }

    // ── Record Stock-In ────────────────────────────────────────────
    public class RecordStockInViewModel
    {
        [Required(ErrorMessage = "Please select a product")]
        [Display(Name = "Product")]
        public int IShopProductID { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 99999, ErrorMessage = "Quantity must be at least 1")]
        [Display(Name = "Quantity Received")]
        public int IQuantityAdded { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [Display(Name = "Stock-In Date")]
        public DateTime DTStockInDate { get; set; }

        [Display(Name = "Notes (optional)")]
        [StringLength(500)]
        public string VNotes { get; set; }

        // For product dropdown
        public List<SelectListItem> ShopProductOptions { get; set; }
    }

    // ── Stock-In History ───────────────────────────────────────────
    public class StockInHistoryViewModel
    {
        public List<StockInRowViewModel> Records { get; set; }
        public int ShopID { get; set; }
    }

    public class StockInRowViewModel
    {
        public int IStockInID { get; set; }
        public string VProductName { get; set; }
        public int IQuantityAdded { get; set; }
        public DateTime DTStockInDate { get; set; }
        public string VNotes { get; set; }
    }
    // ── Record Sale ───────────────────────────────────────────────
    public class RecordSaleViewModel
    {
        [Required(ErrorMessage = "Please select a product")]
        [Display(Name = "Product Sold")]
        public int IShopProductID { get; set; }

        [Required(ErrorMessage = "Quantity sold is required")]
        [Range(0.01, 99999, ErrorMessage = "Quantity must be greater than 0")]
        [Display(Name = "Quantity Sold")]
        public decimal DQuantitySold { get; set; }

        [Required(ErrorMessage = "Sale date is required")]
        [Display(Name = "Date of Sale")]
        public DateTime DSaleDate { get; set; }

        [Display(Name = "Notes")]
        public string VNotes { get; set; }

        public List<SelectListItem> ShopProductOptions { get; set; }

        public RecordSaleViewModel()
        {
            DSaleDate = DateTime.Today;
            DQuantitySold = 1;
        }
    }

    // ── Sale History ───────────────────────────────────────────────
    public class SaleHistoryViewModel
    {
        public List<SaleRowViewModel> Sales { get; set; }
        public int ShopID { get; set; }
    }

    public class SaleRowViewModel
    {
        public long ISaleID { get; set; }
        public string VProductName { get; set; }
        public decimal DQuantitySold { get; set; }
        public DateTime DSaleDate { get; set; }
        public decimal? DUnitPrice { get; set; }
        public decimal DStockAfterSale { get; set; }
        public string VNotes { get; set; }
    }
}
