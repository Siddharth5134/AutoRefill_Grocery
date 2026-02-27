using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.ViewModels
{
    // Used for Create and Edit form
    public class ProductFormViewModel
    {
        public int IProductID { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [Display(Name = "Product Name")]
        [StringLength(255, ErrorMessage = "Name too long")]
        public string VProductName { get; set; }

        [Display(Name = "Master Category")]
        public int? ICategoryID { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Default Unit Price (₹)")]
        [Range(0, 999999, ErrorMessage = "Price must be 0 or more")]
        public decimal DVDefaultUnitPrice { get; set; }

        // For category dropdown
        public List<SelectListItem> CategoryOptions { get; set; }
        
        // Note: NewCategory support might require adding to Category table first 
        // in a real app, but for now we focus on the existing categories.
        public string NewCategory { get; set; } 
    }

    // Used for the products list page
    public class ProductListViewModel
    {
        public List<ProductRowViewModel> Products { get; set; }
        public string SearchTerm { get; set; }
        public int? SelectedCategoryID { get; set; }
        public List<Category> Categories { get; set; }
        public int TotalCount { get; set; }
    }

    public class ProductRowViewModel
    {
        public int IProductID { get; set; }
        public string VProductName { get; set; }
        public string VCategoryName { get; set; }
        public decimal DVDefaultUnitPrice { get; set; }
        public int ShopCount { get; set; }
    }
}
